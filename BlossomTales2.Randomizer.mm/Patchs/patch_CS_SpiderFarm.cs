// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace BlossomTales2
{
    public class patch_CS_SpiderFarm : CS_SpiderFarm
    {
        public void talkFarmer()
        {
            Mod_SkipFarmerDialog();
        }

        private void Mod_SkipFarmerDialog()
        {
            hideFarmer();
        }
    }
}
