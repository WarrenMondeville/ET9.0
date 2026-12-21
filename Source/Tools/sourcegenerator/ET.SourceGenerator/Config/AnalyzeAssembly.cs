using System.IO;

namespace ET
{
    public static class AnalyzeAssembly
    {
        private const string Core = "ET.Core";
        private const string Model = "ET.Model";
        private const string View = "ET.View";

        public static readonly string[] AllHotfix =
        [
            Model, View
        ];

        public static readonly string[] AllModel =
        [
            Model, View
        ];

        public static readonly string[] AllModelHotfix =
        [
            Model, View
        ];
        
        public static readonly string[] All =
        [
            Core, Model, View
        ];
        
        public static readonly string[] AllLogicModel =
        [
            Model
        ];
    }
    
}
