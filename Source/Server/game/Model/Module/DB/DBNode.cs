using Cysharp.Threading.Tasks;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Linq.Expressions;
using System;

namespace Lemon.Server
{
    /// <summary>
    /// 用来缓存数据
    /// </summary>
    public partial class DBNode: Entity, IAwake<string, string, int>
    {
        public const int TaskCount = 32;

        public MongoClient mongoClient;
        public IMongoDatabase database;

        public void Awake(string dbConnection, string dbName, int zone)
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

        public async UniTask<T> Query<T>(long id, string collection = null) where T : Entity
        {
		    using (await this.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.DB, id % DBNode.TaskCount))
		    {
			    IAsyncCursor<T> cursor = await this.GetCollection<T>(collection).FindAsync(d => d.Id == id);

			    return await cursor.FirstOrDefaultAsync();
		    }
        }

        public async UniTask<List<T>> Query<T>(Expression<Func<T, bool>> filter, string collection = null) where T : Entity
        {
		    using (await this.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.DB, RandomGenerator.RandInt64() % DBNode.TaskCount))
		    {
			    IAsyncCursor<T> cursor = await this.GetCollection<T>(collection).FindAsync(filter);

			    return await cursor.ToListAsync();
		    }
        }

        public async UniTask<List<T>> Query<T>(long taskId, Expression<Func<T, bool>> filter, string collection = null) where T : Entity
        {
		    using (await this.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.DB, taskId % DBNode.TaskCount))
		    {
			    IAsyncCursor<T> cursor = await this.GetCollection<T>(collection).FindAsync(filter);

			    return await cursor.ToListAsync();
		    }
        }

        public async UniTask Query(long id, List<string> collectionNames, List<Entity> result)
        {
		    if (collectionNames == null || collectionNames.Count == 0)
		    {
			    return;
		    }

		    using (await this.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.DB, id % DBNode.TaskCount))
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

        public async UniTask<List<T>> QueryJson<T>(string json, string collection = null) where T : Entity
        {
		    using (await this.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.DB, RandomGenerator.RandInt64() % DBNode.TaskCount))
		    {
			    FilterDefinition<T> filterDefinition = new JsonFilterDefinition<T>(json);
			    IAsyncCursor<T> cursor = await this.GetCollection<T>(collection).FindAsync(filterDefinition);
			    return await cursor.ToListAsync();
		    }
        }

        public async UniTask<List<T>> QueryJson<T>(long taskId, string json, string collection = null) where T : Entity
        {
		    using (await this.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.DB, RandomGenerator.RandInt64() % DBNode.TaskCount))
		    {
			    FilterDefinition<T> filterDefinition = new JsonFilterDefinition<T>(json);
			    IAsyncCursor<T> cursor = await this.GetCollection<T>(collection).FindAsync(filterDefinition);
			    return await cursor.ToListAsync();
		    }
        }

        public async UniTask InsertBatch<T>(IEnumerable<T> list, string collection = null) where T: Entity
        {
		    if (collection == null)
		    {
			    collection = typeof (T).Name;
		    }

		    using (await this.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.DB, RandomGenerator.RandInt64() % DBNode.TaskCount))
		    {
			    await this.GetCollection(collection).InsertManyAsync(list);
		    }
        }

        public async UniTask Save<T>(T entity, string collection = null) where T : Entity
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

		    using (await this.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.DB, entity.Id % DBNode.TaskCount))
		    {
			    await this.GetCollection(collection).ReplaceOneAsync(d => d.Id == entity.Id, entity, new ReplaceOptions { IsUpsert = true });
		    }
        }

        public async UniTask Save<T>(long taskId, T entity, string collection = null) where T : Entity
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

		    using (await this.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.DB, taskId % DBNode.TaskCount))
		    {
			    await this.GetCollection(collection).ReplaceOneAsync(d => d.Id == entity.Id, entity, new ReplaceOptions { IsUpsert = true });
		    }
        }

        public async UniTask Save(long id, List<Entity> entities)
        {
		    if (entities == null)
		    {
			    Log.Error($"save entity is null");
			    return;
		    }

		    using (await this.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.DB, id % DBNode.TaskCount))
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

        public async UniTask SaveNotWait<T>(T entity, long taskId = 0, string collection = null) where T : Entity
        {
		    if (taskId == 0)
		    {
			    await this.Save(entity, collection);

			    return;
		    }

		    await this.Save(taskId, entity, collection);
        }

        public async UniTask<long> Remove<T>(long id, string collection = null) where T : Entity
        {
		    using (await this.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.DB, id % DBNode.TaskCount))
		    {
			    DeleteResult result = await this.GetCollection<T>(collection).DeleteOneAsync(d => d.Id == id);

			    return result.DeletedCount;
		    }
        }

        public async UniTask<long> Remove<T>(long taskId, long id, string collection = null) where T : Entity
        {
		    using (await this.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.DB, taskId % DBNode.TaskCount))
		    {
			    DeleteResult result = await this.GetCollection<T>(collection).DeleteOneAsync(d => d.Id == id);

			    return result.DeletedCount;
		    }
        }

        public async UniTask<long> Remove<T>(Expression<Func<T, bool>> filter, string collection = null) where T : Entity
        {
		    using (await this.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.DB, RandomGenerator.RandInt64() % DBNode.TaskCount))
		    {
			    DeleteResult result = await this.GetCollection<T>(collection).DeleteManyAsync(filter);

			    return result.DeletedCount;
		    }
        }

        public async UniTask<long> Remove<T>(long taskId, Expression<Func<T, bool>> filter, string collection = null) where T : Entity
        {
		    using (await this.Root().GetNode<CoroutineLockNode>().Wait(CoroutineLockType.DB, taskId % DBNode.TaskCount))
		    {
			    DeleteResult result = await this.GetCollection<T>(collection).DeleteManyAsync(filter);

			    return result.DeletedCount;
		    }
        }

    }
}