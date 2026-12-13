using (var s = new OopsieClocksie.PixelSurface())
{
    s.Clear(OopsieClocksie.OpeningArt.Night);
    s.Text("CURSE LIFTED.",320,112,3,OopsieClocksie.OpeningArt.Paper,true);
    s.Text("TRY THE SNOOZE BUTTON NEXT TIME.",320,151,1,OopsieClocksie.OpeningArt.Warm,true);
    s.Text("COINS 1 X 100 / CLEAR +1000",320,177,1,OopsieClocksie.OpeningArt.Paper,true);
    s.Text("SCORE 001100 / BEST 001100",320,196,1,OopsieClocksie.PixelArt.Gold,true);
    s.Text("SAVED TOTAL 002300",320,215,1,OopsieClocksie.OpeningArt.Warm,true);
    s.Text("> MAIN MENU",320,251,2,OopsieClocksie.OpeningArt.Paper,true);
    s.Upload();
    System.IO.File.WriteAllBytes("Verification/Current/coin-score-typography.png",UnityEngine.ImageConversion.EncodeToPNG(s.Texture));
}
return "Scoring typography rendered in Edit mode; no course replay.";
