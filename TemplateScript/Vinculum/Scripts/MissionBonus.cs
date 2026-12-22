/// <summary>
/// One part of the mod. When a game update removes the method, or the hook cannot go in, only this part turns off
/// (one WARN line in vinculum.log). The rest of the mod keeps working.
/// </summary>
class MissionBonus : ModFeature
{
    public override string Id => "mission.bonus";
    public override string Switch => "mission.bonus";   // a true/false key in the mod's ini

    static readonly Type[] Parameters =
        { typeof(TIMissionTemplate), typeof(TICouncilorState), typeof(TIGameState), typeof(float), typeof(bool) };

    // Static, because the game can call the replacement at any time.
    static Hook<Func<TIMissionResolution_Contested, TIMissionTemplate, TICouncilorState, TIGameState, float, bool, float>> _chance;

    protected override bool Probe(GameProbe p) =>
        p.Method(typeof(TIMissionResolution_Contested), "GetSuccessChance", Parameters) != null;

    protected override void Install() =>
        InstallHook(typeof(TIMissionResolution_Contested), "GetSuccessChance", Parameters,
            (Func<TIMissionResolution_Contested, TIMissionTemplate, TICouncilorState, TIGameState, float, bool, float>)Chance, out _chance);

    float Chance(TIMissionResolution_Contested self, TIMissionTemplate mission, TICouncilorState councilor,
                 TIGameState target, float resourcesSpent, bool reValidateTarget)
    {
        float chance = _chance.Original(self, mission, councilor, target, resourcesSpent, reValidateTarget);
        // A part that is off keeps its hook, so check Active first. The result stays a valid chance.
        if (!Active || !Game.IsPlayer(councilor)) return chance;
        return Math.Max(0f, Math.Min(1f, chance + Options.MissionBonus.Value));
    }
}
