using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TableManager : CSingel<TableManager>
{
    TableConfig config;
    public void init()
    {
        config = new TableConfig();
        config.init();
        AssetManager.loadAsset<TranslateConfig>("config/Translater_data").init();

        AssetManager.loadAsset<Config_n_MapSquareNav>("config/npcdata/asset_mapSquare").init();
    }
}
