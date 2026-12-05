namespace BlossomTales2
{
    internal class patch_CS_Intro : CS_Intro
    {
        public override void Init()
        {
            //Skip the whole intro cutscene
            endCutScene();
        }
    }
}
