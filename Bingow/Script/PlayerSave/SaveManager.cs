using Godot;
using System;
using System.Text.Json;

public partial class SaveManager : Node
{
    private const string SavePath = "user://save.json";

    [Export] private PlayerDataRes playerData;
    [Export] private SaveEvent saveEvent;

    [Export] private BallRes[] ballBallsRes;
    public PlayerDataSave currentData { get; private set; }

    public override void _Ready()
    {
        saveEvent.OnSave += SaveData;
        LoadOrCreateSave();
    }
    public override void _ExitTree()

    {
        saveEvent.OnSave -= SaveData;
    }

    public void LoadOrCreateSave()
    {
        if (!FileAccess.FileExists(SavePath))
        {
            // Passe en mode didacticielle ?
            GD.Print("Aucune sauvegarde trouvee. Creation d'une nouvelle sauvegarde...");
            CreateNewSave();

            SaveData();
            playerData.SetData(currentData);
            return;
        }

        LoadData();
    }

    private void CreateNewSave()
    {
        currentData = new PlayerDataSave();
        currentData.ballInventory = new System.Collections.Generic.Dictionary<EBallId, BallDataSave>();

        for (int i = 0; i < ballBallsRes.Length; i++)
        {
            currentData.ballInventory.Add(ballBallsRes[i].ballName,  new BallDataSave(ballBallsRes[i].ballName, ballBallsRes[i].isUnlocked, ballBallsRes[i].ballLevel)); ;
        }
        SaveData();
        playerData.SetData(currentData);

    }

    public void SaveData()
    {
        try
        {
            string json = JsonSerializer.Serialize(currentData, new JsonSerializerOptions { WriteIndented = true });
            using FileAccess file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Write);

            if (file == null)
            {
                GD.PrintErr("Impossible d ouvrir le fichier en ecriture : " + FileAccess.GetOpenError());
                return;
            }

            file.StoreString(json);
        }
        catch (Exception e)
        {
            GD.PrintErr("Erreur sauvegarde : " + e.Message);
        }
    }

    public void LoadData()
    {
        using FileAccess file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Read);
        if (file == null)
        {
            GD.PrintErr("Impossible de lire la sauvegarde. Creation d une nouvelle...");
            CreateNewSave();
            return;
        }



        string text = file.GetAsText();
        if (string.IsNullOrWhiteSpace(text))
        {
            CreateNewSave();

            return;
        }

        try
        {
            GD.Print("data trouve");
            currentData = JsonSerializer.Deserialize<PlayerDataSave>(text);

            playerData.SetData(currentData);
        }
        catch (Exception e)
        {
            GD.PrintErr("Sauvegarde corrompue (" + e.Message + "). Creation d une nouvelle...");
            CreateNewSave();
        }


    }
}