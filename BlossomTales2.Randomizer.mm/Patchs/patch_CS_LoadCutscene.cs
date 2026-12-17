namespace BlossomTales2
{
    internal class patch_CS_LoadCutscene : CS_LoadCutscene
    {
        public override void Init()
        {
            //Skip the loading recap cutscene.
            endCutScene();
        }
    }
}
