using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class LogicTests
{
    private SlotConfig _config;
    private readonly List<Object> _created = new List<Object>();

    [SetUp]
    public void SetUp()
    {
        var cherry = MakeSymbol(SymbolId.Cherry, 34, 4f, false);
        var bell = MakeSymbol(SymbolId.Bell, 28, 8f, false);
        var bar = MakeSymbol(SymbolId.Bar, 22, 20f, false);
        var seven = MakeSymbol(SymbolId.Seven, 9, 80f, false);
        var wild = MakeSymbol(SymbolId.Wild, 3, 0f, true);

        _config = ScriptableObject.CreateInstance<SlotConfig>();
        _created.Add(_config);

        var so = new SerializedObject(_config);
        var prop = so.FindProperty("_symbols");
        var all = new[] { cherry, bell, bar, seven, wild };
        prop.arraySize = all.Length;
        for (int i = 0; i < all.Length; i++)
            prop.GetArrayElementAtIndex(i).objectReferenceValue = all[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    [TearDown]
    public void TearDown()
    {
        foreach (var obj in _created)
            Object.DestroyImmediate(obj);
        _created.Clear();
    }

    private SymbolData MakeSymbol(SymbolId id, int weight, float payout, bool isWild)
    {
        var sym = ScriptableObject.CreateInstance<SymbolData>();
        _created.Add(sym);

        var so = new SerializedObject(sym);
        so.FindProperty("_id").enumValueIndex = (int)id;
        so.FindProperty("_weight").intValue = weight;
        so.FindProperty("_payoutMultiplier").floatValue = payout;
        so.FindProperty("_isWild").boolValue = isWild;
        so.ApplyModifiedPropertiesWithoutUndo();
        return sym;
    }

    [Test]
    public void ThreeSevens_PaysJackpot()
    {
        var result = PayoutEvaluator.Evaluate(new[] { SymbolId.Seven, SymbolId.Seven, SymbolId.Seven }, 10, _config);
        Assert.IsTrue(result.IsWin);
        Assert.AreEqual(SymbolId.Seven, result.WinningSymbol);
        Assert.AreEqual(800, result.WinAmount);
    }

    [Test]
    public void CherryWildCherry_SubstitutesCherry()
    {
        var result = PayoutEvaluator.Evaluate(new[] { SymbolId.Cherry, SymbolId.Wild, SymbolId.Cherry }, 10, _config);
        Assert.IsTrue(result.IsWin);
        Assert.AreEqual(SymbolId.Cherry, result.WinningSymbol);
        Assert.AreEqual(40, result.WinAmount);
    }

    [Test]
    public void WildWildBell_SubstitutesBell()
    {
        var result = PayoutEvaluator.Evaluate(new[] { SymbolId.Wild, SymbolId.Wild, SymbolId.Bell }, 10, _config);
        Assert.IsTrue(result.IsWin);
        Assert.AreEqual(SymbolId.Bell, result.WinningSymbol);
        Assert.AreEqual(80, result.WinAmount);
    }

    [Test]
    public void ThreeWilds_PaysAsSeven()
    {
        var result = PayoutEvaluator.Evaluate(new[] { SymbolId.Wild, SymbolId.Wild, SymbolId.Wild }, 10, _config);
        Assert.IsTrue(result.IsWin);
        Assert.AreEqual(SymbolId.Seven, result.WinningSymbol);
        Assert.AreEqual(800, result.WinAmount);
    }

    [Test]
    public void CherryWildBell_IsNotAWin()
    {
        var result = PayoutEvaluator.Evaluate(new[] { SymbolId.Cherry, SymbolId.Wild, SymbolId.Bell }, 10, _config);
        Assert.IsFalse(result.IsWin);
        Assert.AreEqual(0, result.WinAmount);
    }

    [Test]
    public void BellBellCherry_IsNotAWin()
    {
        var result = PayoutEvaluator.Evaluate(new[] { SymbolId.Bell, SymbolId.Bell, SymbolId.Cherry }, 10, _config);
        Assert.IsFalse(result.IsWin);
        Assert.AreEqual(0, result.WinAmount);
    }

    [Test]
    public void LeadingAndTrailingWild_PayMatchingSymbol()
    {
        var leading = PayoutEvaluator.Evaluate(new[] { SymbolId.Wild, SymbolId.Cherry, SymbolId.Cherry }, 25, _config);
        Assert.IsTrue(leading.IsWin);
        Assert.AreEqual(SymbolId.Cherry, leading.WinningSymbol);
        Assert.AreEqual(100, leading.WinAmount);

        var trailing = PayoutEvaluator.Evaluate(new[] { SymbolId.Bar, SymbolId.Bar, SymbolId.Wild }, 50, _config);
        Assert.IsTrue(trailing.IsWin);
        Assert.AreEqual(SymbolId.Bar, trailing.WinningSymbol);
        Assert.AreEqual(1000, trailing.WinAmount);
    }

    [Test]
    public void WeightedRng_SameSeedProducesSameSequence()
    {
        var rngA = new WeightedRng(_config.Symbols, seed: 42);
        var rngB = new WeightedRng(_config.Symbols, seed: 42);

        for (int i = 0; i < 50; i++)
            Assert.AreEqual(rngA.RollOne(), rngB.RollOne());
    }

    [Test]
    public void WeightedRng_DistributionMatchesWeights()
    {
        var rng = new WeightedRng(_config.Symbols, seed: 42);
        var counts = new Dictionary<SymbolId, int>();
        const int rolls = 10000;

        for (int i = 0; i < rolls; i++)
        {
            var id = rng.RollOne();
            counts[id] = counts.TryGetValue(id, out int c) ? c + 1 : 1;
        }

        // Cherry weight is 34/96 (~35.4%); allow comfortable margin for random variance
        float cherryRate = counts[SymbolId.Cherry] / (float)rolls;
        Assert.That(cherryRate, Is.InRange(0.32f, 0.39f));
        Assert.Greater(counts[SymbolId.Cherry], counts[SymbolId.Seven]);
        Assert.AreEqual(5, counts.Count);
    }

    [Test]
    public void SlotConfigAsset_HasValidSymbolsAndWeights()
    {
        var asset = AssetDatabase.LoadAssetAtPath<SlotConfig>("Assets/Data/SlotConfig.asset");
        Assert.IsNotNull(asset);
        Assert.AreEqual(5, asset.Symbols.Count);

        int totalWeight = 0;
        foreach (var sym in asset.Symbols)
        {
            Assert.IsNotNull(sym);
            Assert.Greater(sym.Weight, 0);
            totalWeight += sym.Weight;
        }
        Assert.Greater(totalWeight, 0);
    }
}
