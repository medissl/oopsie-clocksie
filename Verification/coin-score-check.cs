// Bounded scoring check. Restores all saved records touched by this test.
var checks = new System.Collections.Generic.List<string>();
void Check(bool pass, string label) { if (!pass) throw new System.Exception(label); checks.Add(label); }
var keys = new[] { "Clocksie.BestScore.4", "Clocksie.BestCoins.4", "Clocksie.BestScore.5", "Clocksie.BestCoins.5", "Clocksie.UnlockedLevel", "Clocksie.IntroSeen" };
var original = new System.Collections.Generic.Dictionary<string, int>();
foreach (var key in keys) if (UnityEngine.PlayerPrefs.HasKey(key)) original[key] = UnityEngine.PlayerPrefs.GetInt(key);
OopsieClocksie.ClocksieGame Current() => UnityEngine.Object.FindFirstObjectByType<OopsieClocksie.ClocksieGame>();
async System.Threading.Tasks.Task Wait(System.Func<bool> ready) { double end = UnityEngine.Time.realtimeSinceStartupAsDouble + 10; while (!ready() && UnityEngine.Time.realtimeSinceStartupAsDouble < end) await System.Threading.Tasks.Task.Delay(15); Check(ready(), "scene ready"); }
void Capture(string name, OopsieClocksie.ClocksieGame game) => System.IO.File.WriteAllBytes("Verification/Current/" + name + ".png", UnityEngine.ImageConversion.EncodeToPNG(game.GetComponent<OopsieClocksie.PixelHud>().Frame));
try
{
    await Wait(() => Current() != null && Current().Opening != null);
    for (int i = 0; i < 4; i++) UnityEngine.PlayerPrefs.DeleteKey(keys[i]);
    int otherScore = OopsieClocksie.ClocksieGame.SavedScore, otherCoins = OopsieClocksie.ClocksieGame.SavedCoins;
    Current().LoadChapter(4, true);
    await Wait(() => Current() != null && Current().LevelNumber == 4 && Current().State == OopsieClocksie.RunState.Running);
    var game = Current(); game.PrepareNewRun(); game.StartGameplay();
    game.GiveBlockReward(OopsieClocksie.BlockReward.Coin, game.player.Body.position);
    game.GiveBlockReward(OopsieClocksie.BlockReward.Coin, game.player.Body.position);
    Check(game.Score == 200 && game.Chronons == 2 && game.BestScore == 0, "coins award 100 points each without banking an unfinished attempt");
    game.Die("RETRY"); game.Retry();
    Check(game.Score == 0 && game.Chronons == 0 && game.Deaths == 1 && game.BestScore == 0, "death rolls back only current-attempt coins and points");
    for (int i = 0; i < 3; i++) game.GiveBlockReward(OopsieClocksie.BlockReward.Coin, game.player.Body.position);
    await System.Threading.Tasks.Task.Delay(100); Capture("coin-score-hud", game);
    game.ReachExit();
    Check(game.Score == 1200 && game.ClearBonus == 900 && game.BestScore == 1200 && OopsieClocksie.ClocksieGame.ChapterBestCoins(4) == 3, "chapter exit banks coins, points and death-based clear bonus");
    game.ReachExit(); Check(game.Score == 1200, "duplicate exit cannot award twice");
    await Wait(() => Current() != null && Current().LevelNumber == 5 && Current().State == OopsieClocksie.RunState.Running);
    game = Current(); Check(game.Score == 0 && OopsieClocksie.ClocksieGame.ChapterBestScore(4) == 1200 && OopsieClocksie.ClocksieGame.ChapterBestCoins(4) == 3, "cleared chapter records survive next-scene loading");
    game.GiveBlockReward(OopsieClocksie.BlockReward.Coin, game.player.Body.position); game.Win();
    Check(game.Score == 1100 && game.BestScore == 1100 && OopsieClocksie.ClocksieGame.SavedScore == otherScore + 2300 && OopsieClocksie.ClocksieGame.SavedCoins == otherCoins + 4, "final throne banks its result and sums saved chapter records");
    await System.Threading.Tasks.Task.Delay(100); Capture("coin-score-clear", game);
    game.PrepareNewRun(); game.StartGameplay();
    for (int i = 0; i < 12; i++) { game.Die("RETRY"); game.Retry(); }
    game.Win();
    Check(game.ClearBonus == 100 && game.BestScore == 1100 && OopsieClocksie.ClocksieGame.ChapterBestCoins(5) == 1, "worse replay preserves best records and clear bonus has a floor");
    game.PrepareNewRun(); game.StartGameplay();
    for (int i = 0; i < 4; i++) game.GiveBlockReward(OopsieClocksie.BlockReward.Coin, game.player.Body.position);
    game.Win();
    Check(game.BestScore == 1400 && OopsieClocksie.ClocksieGame.SavedScore == otherScore + 2600 && OopsieClocksie.ClocksieGame.SavedCoins == otherCoins + 7, "better replay replaces its chapter record rather than farming duplicate totals");
    game.Opening.ReturnToMenu(); game.Opening.OpenLevels(); game.Opening.Hover(4);
    await System.Threading.Tasks.Task.Delay(100); Capture("coin-score-records", game);
    string result = "PASSED coin scoring and saved chapter records\n" + string.Join("\n", checks);
    System.IO.File.WriteAllText("Verification/Current/coin-score-result.txt", result); return result;
}
finally
{
    foreach (var key in keys) { if (original.TryGetValue(key, out var value)) UnityEngine.PlayerPrefs.SetInt(key, value); else UnityEngine.PlayerPrefs.DeleteKey(key); }
    UnityEngine.PlayerPrefs.Save();
    if (Current() != null && Current().Opening != null) Current().Opening.ReturnToMenu();
}
