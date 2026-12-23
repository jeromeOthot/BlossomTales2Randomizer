namespace BlossomTales2
{
    public class patch_CS_QueenBee : CS_QueenBee
    {
        public void queenTalk()
        {
            Mod_SkipPreFightDialog();
        }

        public void speakThank()
        {
            //Removed some dialogs.
            Game1.Dialoger.AddLine("Queen Bee: Bring the <H>10 <H>Honeycombs back to me and I shall grant you a sweet reward!", returnToStartPos);
        }

        private void Mod_SkipPreFightDialog()
        {
            startFight();
        }
    }
}
