using Game.Serialization;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Levels
{   


    public sealed class LevelRepository
    {
        private readonly Dictionary<string, FormalLevel> _formalLevels;//正式关卡，语义和_customLevels自定义关卡相对

        public LevelCatalog Catalog { get; }

        public int FormalLevelCount => _formalLevels.Count;

        private LevelRepository(LevelCatalog catalog)
        {
            Catalog = catalog;
            _formalLevels = new Dictionary<string, FormalLevel>(StringComparer.Ordinal);
        }

        public static LevelRepository LoadFormalFromResources(string resourcesRoot = "Levels")
        {
            //按resourcesRoot寻找Jlevel_catalog.json，返回catalog对象
            if (string.IsNullOrWhiteSpace(resourcesRoot))
                throw new ArgumentException("Resources 根路径不能为空。", nameof(resourcesRoot));//有默认值，但传null、" "会绕过默认值触发此分支。
            
            string root = resourcesRoot.TrimEnd('/');//去除Levels末尾的“/”，Levels/ -> Levels
            
            TextAsset catalogAsset = Resources.Load<TextAsset>(root + "/level_catalog");//UnityEngine.TextAsset,文本类资源的对象
            if (catalogAsset == null)
                throw new InvalidOperationException($"找不到关卡目录 JSON：Resources/{root}/level_catalog.json");

            LevelCatalog catalog = GameJson.Deserialize<LevelCatalog>(catalogAsset.text);
            if (catalog.LevelIds == null)
                throw new InvalidOperationException("关卡目录缺少 levelIds。");

            LevelRepository repository = new LevelRepository(catalog);
            for(int i = 0; i < catalog.LevelIds.Count; i++)
            {
                string levelId = catalog.LevelIds[i];
                if (string.IsNullOrWhiteSpace(levelId))
                    throw new InvalidOperationException($"关卡目录 levelIds[{i}] 为空。");
                if (repository._formalLevels.ContainsKey(levelId))
                    throw new InvalidOperationException($"关卡目录中关卡 ID 重复：{levelId}");
                LevelContent content = LoadJson<LevelContent>($"{root}/{levelId}.content");//比如D:\UnityProject\Demo2\Assets\Game\Resources\Levels\LEVEL_001.content.json
                LevelRewardConfig rewards = LoadJson<LevelRewardConfig>($"{root}/{levelId}.rewards");
                if (!string.Equals(content.Id, levelId, StringComparison.Ordinal))
                    throw new InvalidOperationException($"关卡 {levelId} 的内容 id 与目录不一致：{content.Id}");
                if (!string.Equals(rewards.LevelId, levelId, StringComparison.Ordinal))
                    throw new InvalidOperationException($"关卡 {levelId} 的奖励 levelId 与目录不一致：{rewards.LevelId}");
                repository._formalLevels.Add(levelId, new FormalLevel(content, rewards));
            }
            return repository;//关卡目录+各正式关卡（关卡内容+通关奖励）
        }


        public bool TryGetFormalLevel(string levelId, out FormalLevel formalLevel)
        {
            if (!string.IsNullOrWhiteSpace(levelId) && _formalLevels.TryGetValue(levelId, out FormalLevel formal))
            {
                formalLevel = formal;
                return true;
            }

            formalLevel = null;
            return false;
        }

        public bool TryGetContent(string levelId, out LevelContent content)
        {
            if (!string.IsNullOrWhiteSpace(levelId) && _formalLevels.TryGetValue(levelId, out FormalLevel formal))
            {
                content = formal.Content;
                return true;
            }

            content = null;
            return false;
        }

        public bool TryGetRewards(string levelId, out LevelRewardConfig rewards)
        {
            if (!string.IsNullOrWhiteSpace(levelId) && _formalLevels.TryGetValue(levelId, out FormalLevel formal))
            {
                rewards = formal.Rewards;
                return true;
            }

            rewards = null;
            return false;
        }




        









        //resourcePath设置好的，{root}/{levelId}.content、{root}/{levelId}.rewards
        //{root}传进来就是\Resources\Levels
        //样例：D:\UnityProject\Demo2\Assets\Game\Resources\Levels\LEVEL_001.content.json
        //样例：D:\UnityProject\Demo2\Assets\Game\Resources\Levels\LEVEL_001.rewards.json
        private static T LoadJson<T>(string resourcePath) where T : class
        {
            TextAsset asset = Resources.Load<TextAsset>(resourcePath);
            if (asset == null)
            {
                throw new InvalidOperationException($"找不到 JSON 资源：Resources/{resourcePath}.json");
            }
            return GameJson.Deserialize<T>(asset.text);

        }

        
    }

   
}
