using System.Collections.Generic;
using UnityEngine;

namespace ET.Client
{
    [EnableMethod]
    [ComponentOf(typeof(Scene))]
    public partial class RedDotComponent: Entity,IAwake,IDestroy
    {
        public Dictionary<string,  ListComponent<string>  > RedDotNodeParentsDict = new Dictionary<string, ListComponent<string>>();

        public HashSet<string> RedDotNodeNeedShowSet = new HashSet<string>();
        
        public Dictionary<string, int> RetainViewCount = new Dictionary<string, int>();
        
        public Dictionary<string, string> ToParentDict = new Dictionary<string, string>();
        
        public Dictionary<string, int> RedDotNodeRetainCount = new Dictionary<string, int>(); 
        
        public Dictionary<string, RedDotMonoView> RedDotMonoViewDict = new Dictionary<string, RedDotMonoView>();

        private void Awake()
        {
           //Game.Scene.GetComponent<ResourcesComponent>().LoadBundleAsync("RedDot".StringToAB()).NoContext();
        }

        private void Destroy()
        {
            foreach (var List in this.RedDotNodeParentsDict.Values)
            {
                List.Dispose();
            }
            this.RedDotNodeParentsDict.Clear();
            this.ToParentDict.Clear();
            this.RedDotNodeRetainCount.Clear();
            this.RedDotMonoViewDict.Clear();
            this.RedDotNodeNeedShowSet.Clear();
            this.RetainViewCount.Clear();
        }

        public void AddRedDotNode(string parent, string target, bool isNeedShowNum)
        {
            if (string.IsNullOrEmpty(target))
            {
                Log.Error($"target is null");
                return;
            }

            if (string.IsNullOrEmpty(parent))
            {
                Log.Error($"parent is null");
                return;
            }

            if (this.ToParentDict.ContainsKey(target))
            {
                Log.Error($"{target} is already exist!");
                return;
            }

            this.ToParentDict.Add(target, parent);

            if ( !this.RedDotNodeRetainCount.ContainsKey(target) )
            {
                this.RedDotNodeRetainCount.Add(target, 0);
            }

            if (!this.RedDotNodeNeedShowSet.Contains(parent) && isNeedShowNum)
            {
                this.RedDotNodeNeedShowSet.Add(parent);
            }

            if (!this.RetainViewCount.ContainsKey(target))
            {
                this.RetainViewCount.Add(target, 0);
            }

            if (!this.RedDotNodeRetainCount.ContainsKey(parent))
            {
                this.RedDotNodeRetainCount.Add(parent, 0);
            }

            if (this.RedDotNodeParentsDict.TryGetValue(parent, out ListComponent<string> list))
            {
                list.Add(target);
                return;
            }

            var listComponent = ListComponent<string>.Create();
            listComponent.Add(target);
            this.RedDotNodeParentsDict.Add(parent, listComponent);
        }

        public void RemoveRedDotNode(string target)
        {
            if (!this.ToParentDict.TryGetValue(target, out string parent))
            {
                return ;
            }

            if (!this.IsLeafNode(target))
            {
                Log.Error("can not remove parent node!");
                return ;
            }

            this.UpdateLogicNodeRetainCount(target, false);
            this.ToParentDict.Remove(target);
            if (!string.IsNullOrEmpty(parent))
            {
                this.RedDotNodeParentsDict[parent].Remove(target);
                if ( this.RedDotNodeParentsDict[parent].Count <= 0 )
                {
                    this.RedDotNodeParentsDict[parent].Dispose();
                    this.RedDotNodeParentsDict.Remove(parent);
                    this.RedDotNodeNeedShowSet.Remove(parent);
                }
            }
            this.RedDotNodeRetainCount.Remove(target);
        }

        public void AddRedDotView(string target, RedDotMonoView monoView)
        {
            if (!this.RedDotNodeRetainCount.TryGetValue(target, out int retainCount))
            {
                Log.Error("redDot Node never added :" + target);
                return;
            }

            this.RedDotMonoViewDict[target] = monoView;

            if (retainCount == 0)
            {
                return;
            }
            monoView.Show(this.GetORedDotGameObjectFromPool());
        }

        public void RemoveRedDotView(string target, out RedDotMonoView monoView)
        {
            if (this.RedDotMonoViewDict.TryGetValue(target, out monoView))
            {
                this.RedDotMonoViewDict.Remove(target);
            }

            if (monoView == null || !monoView.isRedDotActive)
            {
                return;
            }
            this.RecycleRedDotGameObject(monoView.Recovery());
        }

        public bool IsLeafNode(string target)
        {
            return !this.RedDotNodeParentsDict.ContainsKey(target);
        }

        public bool HideRedDotNode(string target)
        {
            if (!this.IsLeafNode(target))
            {
                Log.Error("can not hide parent node!"+target);
                return false;
            }

            this.UpdateLogicNodeRetainCount(target, false);
            return true;
        }

        public bool ShowRedDotNode(string target)
        {
            if (!this.IsLeafNode(target))
            {
                Log.Error("can not show parent node : " + target);
                return false;
            }

            this.UpdateLogicNodeRetainCount(target);
            return true;
        }

        private void UpdateLogicNodeRetainCount(string target, bool isRaiseRetainCount = true)
        {
            if (!this.RedDotNodeRetainCount.ContainsKey(target))
            {
                Log.Error($"redDot logic node {target} is not exist!");
                return;
            }

            if (!this.IsLeafNode(target))
            {
                Log.Error($"redDot logic node {target} is not leaf node!");
                return;
            }

            if (isRaiseRetainCount)
            {
                if (this.RedDotNodeRetainCount[target] == 1)
                {
                    Log.Error($"redDot logic node {target} RetainCount is already one!");
                    return;
                }

                this.RedDotNodeRetainCount[target] += 1;
                if (this.RedDotNodeRetainCount[target] != 1)
                {
                    Log.Error($"redDot logic node {target} RetainCount is {this.RedDotNodeRetainCount[target]}, number error!");
                    return;
                }
            }
            else
            {
                if (this.RedDotNodeRetainCount[target] != 1)
                {
                    Log.Error($"redDot logic node {target} is not show status, RetainCount is {this.RedDotNodeRetainCount[target]}");
                    return;
                }
                this.RedDotNodeRetainCount[target] += -1;
            }

            int curr = this.RedDotNodeRetainCount[target];

            if ( curr < 0 || curr > 1 )
            {
                Log.Error("count is error, redDot node is logic error!");
                return;
            }

            if (this.RedDotMonoViewDict.TryGetValue(target, out RedDotMonoView redDotMonoView))
            {
                if (isRaiseRetainCount)
                {
                    redDotMonoView.Show(this.GetORedDotGameObjectFromPool());
                }
                else
                {
                    this.RecycleRedDotGameObject(redDotMonoView.Recovery());
                }
            }
            bool isParentExist = this.ToParentDict.TryGetValue(target, out string parent);
            while (isParentExist)
            {
                this.RedDotNodeRetainCount[parent] += isRaiseRetainCount ?  1 : -1;

                if (this.RedDotNodeRetainCount[parent] >= 1 && isRaiseRetainCount )
                {
                    if (this.RedDotMonoViewDict.TryGetValue(parent, out redDotMonoView))
                    {
                        if (!redDotMonoView.isRedDotActive)
                        {
                            redDotMonoView.Show(this.GetORedDotGameObjectFromPool());
                        }
                    }
                }

                if (this.RedDotNodeRetainCount[parent] == 0 && !isRaiseRetainCount )
                {
                    if (this.RedDotMonoViewDict.TryGetValue(parent, out redDotMonoView))
                    {
                        this.RecycleRedDotGameObject(redDotMonoView.Recovery());
                    }
                }
                isParentExist = this.ToParentDict.TryGetValue(parent, out parent);
            }
        }

        public void RefreshRedDotViewCount(string target, int Count)
        {
            if (!this.IsLeafNode(target))
            {
                Log.Error("can not refresh parent node view count");
                return;
            }

            this.RedDotMonoViewDict.TryGetValue(target, out RedDotMonoView redDotMonoView);

            this.RetainViewCount[target] = Count;

            if (this.RedDotNodeNeedShowSet.Contains(target) && redDotMonoView != null)
            {
                redDotMonoView.RefreshRedDotCount(this.RetainViewCount[target]);
            }

            bool isParentExist = this.ToParentDict.TryGetValue(target, out string parent);

            while (isParentExist)
            {
                var viewCount = 0;

                foreach (var childNode in this.RedDotNodeParentsDict[parent])
                {
                    viewCount += this.RetainViewCount[childNode];
                }

                this.RetainViewCount[parent] = viewCount;

                if (this.RedDotMonoViewDict.TryGetValue(parent, out redDotMonoView))
                {
                    if (this.RedDotNodeNeedShowSet.Contains(parent))
                    {
                        redDotMonoView.RefreshRedDotCount(this.RetainViewCount[parent]);
                    }
                }
                isParentExist = this.ToParentDict.TryGetValue(parent, out parent);
            }
        }

        public GameObject GetORedDotGameObjectFromPool()
        {
            return GameObjectPoolHelper.GetObjectFromPool("RedDot",true);
        }

        public void RecycleRedDotGameObject(GameObject go)
        {
            GameObjectPoolHelper.ReturnTransformToPool(go.transform);
        }

        public class RedDotComponent_AwakeSystem: AwakeSystem<RedDotComponent>
        {
            protected override void Awake(RedDotComponent self)
            {
                self.Awake();
            }
        }

        public class RedDotComponent_DestroySystem: DestroySystem<RedDotComponent>
        {
            protected override void Destroy(RedDotComponent self)
            {
                self.Destroy();
            }
        }
    }
}