using System;

namespace NovelMinigame.Core
{
    [Serializable]
    public class ScenarioLine
    {
        public string Type;        // dialogue / background / bgm / scene_change / end
        public string Character;   // キャラクター名
        public string Expression;  // 表情キー
        public string Text;        // セリフ
        public string Background;  // 背景画像キー
        public string Bgm;         // BGMキー
        public string Position;    // left / center / right

        public static ScenarioLine FromCsvRow(string[] cols)
        {
            return new ScenarioLine
            {
                Type       = GetCol(cols, 0),
                Character  = GetCol(cols, 1),
                Expression = GetCol(cols, 2),
                Text       = GetCol(cols, 3),
                Background = GetCol(cols, 4),
                Bgm        = GetCol(cols, 5),
                Position   = GetCol(cols, 6),
            };
        }

        static string GetCol(string[] cols, int i) =>
            i < cols.Length ? cols[i].Trim() : string.Empty;
    }
}
