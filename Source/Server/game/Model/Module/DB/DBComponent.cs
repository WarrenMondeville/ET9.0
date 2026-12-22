using MongoDB.Driver;
using System.Collections.Generic;
using System.Linq.Expressions;
using System;

namespace ET.Server
{
    /// <summary>
    /// 用来缓存数据
    /// </summary>
    [EnableMethod]
    [ChildOf(typeof(DBManagerComponent))]
    public partial class DBComponent: Entity, IAwake<string, string, int>, IDestroy
    {
        public const int TaskCount = 32;

        public MongoClient mongoClient;
        public IMongoDatabase database;

        private void Awake(string dbConnection, string dbName, int zone)
        {
            this.mongoClient = new MongoClient(dbConnection);
            this.database = this.mongoClient.GetDatabase(dbName);
		    }

        private IMongoCollection<T> GetCollection<T>(string collection = null)
        {
		    return this.database.GetCollection<T>(collection ?? typeof (T).Name);
        }

        private IMongoCollection<Entity> GetCollection(string name)
        {
		    return this.database.GetCollection<Entity>(name);
        }

        public async ETTask<T> Query<T>(long id, string collection = null) where T : Entity
        {
		    using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.DB, id % DBComponent.TaskCount))
		    {
			    IAsyncCursor<T> cursor = await this.GetCollection<T>(collection).FindAsync(d => d.Id == id);

			    return await cursor.FirstOrDefaultAsync();
		    }
        }

        public async ETTask<List<T>> Query<T>(Expression<Func<T, bool>> filter, string collection = null) where T : Entity
        {
		    using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.DB, RandomGenerator.RandInt64() % DBComponent.TaskCount))
		    {
			    IAsyncCursor<T> cursor = await this.GetCollection<T>(collection).FindAsync(filter);

			    return await cursor.ToListAsync();
		    }
        }

        public async ETTask<List<T>> Query<T>(long taskId, Expression<Func<T, bool>> filter, string collection = null) where T : Entity
        {
		    using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.DB, taskId % DBComponent.TaskCount))
		    {
			    IAsyncCursor<T> cursor = await this.GetCollection<T>(collection).FindAsync(filter);

			    return await cursor.ToListAsync();
		    }
        }

        public async ETTask Query(long id, List<string> collectionNames, List<Entity> result)
        {
		    if (collectionNames == null || collectionNames.Count == 0)
		    {
			    return;
		    }

		    using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.DB, id % DBComponent.TaskCount))
		    {
			    foreach (string collectionName in collectionNames)
			    {
				    IAsyncCursor<Entity> cursor = await this.GetCollection(collectionName).FindAsync(d => d.Id == id);

				    Entity e = await cursor.FirstOrDefaultAsync();

				    if (e == null)
				    {
					    continue;
				    }

				    result.Add(e);
			    }
		    }
        }

        public async ETTask<List<T>> QueryJson<T>(string json, string collection = null) where T : Entity
        {
		    using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.DB, RandomGenerator.RandInt64() % DBComponent.TaskCount))
		    {
			    FilterDefinition<T> filterDefinition = new JsonFilterDefinition<T>(json);
			    IAsyncCursor<T> cursor = await this.GetCollection<T>(collection).FindAsync(filterDefinition);
			    return await cursor.ToListAsync();
		    }
        }

        public async ETTask<List<T>> QueryJson<T>(long taskId, string json, string collection = null) where T : Entity
        {
		    using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.DB, RandomGenerator.RandInt64() % DBComponent.TaskCount))
		    {
			    FilterDefinition<T> filterDefinition = new JsonFilterDefinition<T>(json);
			    IAsyncCursor<T> cursor = await this.GetCollection<T>(collection).FindAsync(filterDefinition);
			    return await cursor.ToListAsync();
		    }
        }

        public async ETTask InsertBatch<T>(IEnumerable<T> list, string collection = null) where T: Entity
        {
		    if (collection == null)
		    {
			    collection = typeof (T).Name;
		    }

		    using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.DB, RandomGenerator.RandInt64() % DBComponent.TaskCount))
		    {
			    await this.GetCollection(collection).InsertManyAsync(list);
		    }
        }

        public async ETTask Save<T>(T entity, string collection = null) where T : Entity
        {
		    if (entity == null)
		    {
			    Log.Error($"save entity is null: {typeof (T).Name}");

			    return;
		    }

		    if (collection == null)
		    {
			    collection = entity.GetType().Name;
		    }

		    using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.DB, entity.Id % DBComponent.TaskCount))
		    {
			    await this.GetCollection(collection).ReplaceOneAsync(d => d.Id == entity.Id, entity, new ReplaceOptions { IsUpsert = true });
		    }
        }

        public async ETTask Save<T>(long taskId, T entity, string collection = null) where T : Entity
        {
		    if (entity == null)
		    {
			    Log.Error($"save entity is null: {typeof (T).Name}");

			    return;
		    }

		    if (collection == null)
		    {
			    collection = entity.GetType().Name;
		    }

		    using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.DB, taskId % DBComponent.TaskCount))
		    {
			    await this.GetCollection(collection).ReplaceOneAsync(d => d.Id == entity.Id, entity, new ReplaceOptions { IsUpsert = true });
		    }
        }

        public async ETTask Save(long id, List<Entity> entities)
        {
		    if (entities == null)
		    {
			    Log.Error($"save entity is null");
			    return;
		    }

		    using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.DB, id % DBComponent.TaskCount))
		    {
			    foreach (Entity entity in entities)
			    {
				    if (entity == null)
				    {
					    continue;
				    }

				    await this.GetCollection(entity.GetType().Name)
						    .ReplaceOneAsync(d => d.Id == entity.Id, entity, new ReplaceOptions { IsUpsert = true });
			    }
		    }
        }

        public async ETTask SaveNotWait<T>(T entity, long taskId = 0, string collection = null) where T : Entity
        {
		    if (taskId == 0)
		    {
			    await this.Save(entity, collection);

			    return;
		    }

		    await this.Save(taskId, entity, collection);
        }

        public async ETTask<long> Remove<T>(long id, string collection = null) where T : Entity
        {
		    using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.DB, id % DBComponent.TaskCount))
		    {
			    DeleteResult result = await this.GetCollection<T>(collection).DeleteOneAsync(d => d.Id == id);

			    return result.DeletedCount;
		    }
        }

        public async ETTask<long> Remove<T>(long taskId, long id, string collection = null) where T : Entity
        {
		    using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.DB, taskId % DBComponent.TaskCount))
		    {
			    DeleteResult result = await this.GetCollection<T>(collection).DeleteOneAsync(d => d.Id == id);

			    return result.DeletedCount;
		    }
        }

        public async ETTask<long> Remove<T>(Expression<Func<T, bool>> filter, string collection = null) where T : Entity
        {
		    using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.DB, RandomGenerator.RandInt64() % DBComponent.TaskCount))
		    {
			    DeleteResult result = await this.GetCollection<T>(collection).DeleteManyAsync(filter);

			    return result.DeletedCount;
		    }
        }

        public async ETTask<long> Remove<T>(long taskId, Expression<Func<T, bool>> filter, string collection = null) where T : Entity
        {
		    using (await this.Root().GetComponent<CoroutineLockComponent>().Wait(CoroutineLockType.DB, taskId % DBComponent.TaskCount))
		    {
			    DeleteResult result = await this.GetCollection<T>(collection).DeleteManyAsync(filter);

			    return result.DeletedCount;
		    }
        }

        public class DBComponent_string_string_int_AwakeSystem: AwakeSystem<DBComponent, string, string, int>
        {
            protected override void Awake(DBComponent self, string dbConnection, string dbName, int zone)
            {
                self.Awake(dbConnection, dbName, zone);
            }
        }
    }
}