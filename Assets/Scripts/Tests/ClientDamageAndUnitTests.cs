using ET.Client;
using NUnit.Framework;

namespace ET.ClientTests
{
    /// <summary>
    /// 客户端战斗数值：伤害结算公式 + 单位数值读写helper。
    ///
    /// 刻意不经 <c>UnitFactory.Create/CreateMonster</c>：它们会 Publish <c>AfterUnitCreate</c>，
    /// 而客户端那个事件的订阅者 <c>AfterUnitCreate_CreateUnitView</c> 要走 YooAsset 加载单位预制体，
    /// 在 EditMode 单测里没有资源系统（属于 PlayMode / 联调范畴）。这里只造最小的 Unit + NumericComponent。
    /// </summary>
    public class ClientDamageAndUnitTests: ClientTestBase
    {
        private Unit CreateUnit(int configId, int damage, int armor, int dodge)
        {
            Scene currentScene = CurrentScenesComponent.CurrentScene(this.Root) ?? ClientTestHost.CreateCurrentScene(this.Root);
            UnitComponent unitComponent = currentScene.GetComponent<UnitComponent>();

            Unit unit = unitComponent.AddChildWithId<Unit, int>(IdGenerater.Instance.GenerateId(), configId);
            NumericComponent numericComponent = unit.AddComponent<NumericComponent>();
            numericComponent.SetNoEvent(NumericType.DamageValue, damage);
            numericComponent.SetNoEvent(NumericType.ArmorValue, armor);
            numericComponent.SetNoEvent(NumericType.DogeValue, dodge);
            return unit;
        }

        [Test]
        public void CalculateDamage_SubtractsArmor()
        {
            Unit attacker = this.CreateUnit(1001, damage: 100, armor: 0, dodge: 0);
            Unit target = this.CreateUnit(1013, damage: 0, armor: 30, dodge: 0);
            SRandom random = new(1);

            int damage = DamageCalculateHelper.CalculateDamageValue(attacker, target, ref random);

            Assert.AreEqual(70, damage, "100 攻击 - 30 护甲 = 70");
        }

        [Test]
        public void CalculateDamage_IsAtLeastOne_WhenArmorExceedsDamage()
        {
            Unit attacker = this.CreateUnit(1001, damage: 10, armor: 0, dodge: 0);
            Unit target = this.CreateUnit(1013, damage: 0, armor: 200, dodge: 0);
            SRandom random = new(1);

            int damage = DamageCalculateHelper.CalculateDamageValue(attacker, target, ref random);

            Assert.AreEqual(1, damage, "护甲再高也要保底 1 点，否则会卡战斗");
        }

        [Test]
        public void CalculateDamage_ZeroAttackValue_StaysZero()
        {
            // 攻击力为 0 时不走"保底 1 点"分支：0 伤就是 0 伤
            Unit attacker = this.CreateUnit(1001, damage: 0, armor: 0, dodge: 0);
            Unit target = this.CreateUnit(1013, damage: 0, armor: 200, dodge: 0);
            SRandom random = new(1);

            int damage = DamageCalculateHelper.CalculateDamageValue(attacker, target, ref random);

            Assert.AreEqual(0, damage);
        }

        [Test]
        public void CalculateDamage_FullDoge_AlwaysDodges()
        {
            // 闪避率取 [0, 1000000) 的随机数；DogeValue = 1000000 时必定命中闪避分支
            Unit attacker = this.CreateUnit(1001, damage: 100, armor: 0, dodge: 0);
            Unit target = this.CreateUnit(1013, damage: 0, armor: 0, dodge: 1000000);

            for (uint seed = 0; seed < 16; ++seed)
            {
                SRandom random = new(seed);
                int damage = DamageCalculateHelper.CalculateDamageValue(attacker, target, ref random);
                Assert.AreEqual(0, damage, $"seed={seed} 应该闪避成功");
            }
        }

        [Test]
        public void CalculateDamage_ZeroDoge_NeverDodges()
        {
            Unit attacker = this.CreateUnit(1001, damage: 50, armor: 0, dodge: 0);
            Unit target = this.CreateUnit(1013, damage: 0, armor: 20, dodge: 0);

            for (uint seed = 0; seed < 16; ++seed)
            {
                SRandom random = new(seed);
                Assert.AreEqual(30, DamageCalculateHelper.CalculateDamageValue(attacker, target, ref random), $"seed={seed} 不该闪避");
            }
        }

        [Test]
        public void CalculateDamage_IsDeterministicForSameSeed()
        {
            Unit attacker = this.CreateUnit(1001, damage: 100, armor: 0, dodge: 0);
            Unit target = this.CreateUnit(1013, damage: 0, armor: 0, dodge: 500000);

            SRandom first = new(2024);
            SRandom second = new(2024);

            int a = DamageCalculateHelper.CalculateDamageValue(attacker, target, ref first);
            int b = DamageCalculateHelper.CalculateDamageValue(attacker, target, ref second);

            Assert.AreEqual(a, b, "同种子必须同结果，否则战斗回放会漂移");
        }

        [Test]
        public void UnitNumeric_IsAliveAndSetAlive()
        {
            Unit unit = this.CreateUnit(1001, damage: 0, armor: 0, dodge: 0);
            Assert.IsFalse(unit.IsAlive(), "NumericComponent 里没有 IsAlive 时按 0 处理");

            unit.SetAlive(true);
            Assert.IsTrue(unit.IsAlive());

            unit.SetAlive(false);
            Assert.IsFalse(unit.IsAlive());
        }

        [Test]
        public void UnitNumeric_IsAlive_GuardsNullOrDetachedUnit()
        {
            Unit unit = this.CreateUnit(1001, damage: 0, armor: 0, dodge: 0);
            unit.SetAlive(true);

            unit.Dispose();

            Assert.IsFalse(unit.IsAlive(), "已销毁的 unit 必须判死，而不是 NRE");
        }

        [Test]
        public void UnitNumeric_IsAlive_NoNumericComponent_ReturnsFalse()
        {
            Scene currentScene = CurrentScenesComponent.CurrentScene(this.Root) ?? ClientTestHost.CreateCurrentScene(this.Root);
            Unit unit = currentScene.GetComponent<UnitComponent>()
                    .AddChildWithId<Unit, int>(IdGenerater.Instance.GenerateId(), 1001);

            Assert.IsFalse(unit.IsAlive(), "没有 NumericComponent 的单位不能当活着的用");
        }
    }
}
