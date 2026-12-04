using System;
using UnityEngine;
using RMC.Player_Interaction.Damage_Interaction;

using RMC.SaveFile.SaveSerialice;
using Unity.VectorGraphics;
using System.IO;
using System.Collections.Generic;
using UnityEngine.Events;
using Ink_In_Dreams_Interactive.Economy;
///<Recordatorios>
/// Agregar los flac de las mejoras conforme se agreugen.
namespace RMC.Player_Interaction.ThePlayerGeneralManager
{
    [DefaultExecutionOrder(-7777777)]
    public class RMC_ThePlayerGeneralManager : MonoBehaviour
    {   
        [Header ("Events,Pleass Ignore")]
        public UnityEvent<bool> Activate_WallJump = new UnityEvent<bool>();

        

        [Serializable]
        public class RMC_SaveFile_Information 
        {
            [Header ("What character is active")]
            

            [Header ("Ignore")]

            public  bool _WallSlideisAllow = false;
            public  bool  _DoubleJumpisAllow = false; 
            public bool _WalljumpIsAllow = false;
            public  bool _DashIsActive = false;

            public  int _Player_Money = 0;

            public  Vector2 SpawnPoint; 
            //Do Not Give It the Wrong Path (Can be really bad)
            public  string _SafeFilePath = Path_List.DefaultSaveFile_Path; 
            public string PlayerScene; 

            public List<_ShopItem_> allPurcheseItem = new(); 

            //Redundantemente necesario

        }


        #region  Variables for Reference
        [Header ("(This is A Messege: This object DO NOT work has 'part of the object' is a SincronLibrary, this imply in order for this library work need Serialize References)")]
        
        public static RMC_SaveFile_Information Game_Data_FromSave; 
        public static string DefaulPath = Path_List.DefaultSaveFile_Path; 
        public Arkhalis_Movement_Manager Amanager;
        public Ariamis_Movement_Manager AmManager; 

        [Header ("Referencial Data")]
        public GameObject[] Players = new GameObject[1]; 
        public PlayerManager Pmanager; 

        public PlayerStats _ScriptableObject_PlayerStats;

        //Non visible
        public float ArkhalisHPStatus_AfterUpgrades; 
        public float AriamisHPStatus_AfterUpgrades;

        #endregion

        #region Awake 
        void Awake()
        {
            Activate_WallJump.AddListener(_OnActivateWallJump);
            Amanager.enabled = false;
            AmManager.enabled = false;
            if (Pmanager._IsArkhalisActive == true && Pmanager._IsAriamisActive == false)
            {
                Amanager.enabled = true;
            }else if (Pmanager._IsAriamisActive == true && Pmanager._IsArkhalisActive == false)
            {
                AmManager.enabled = true;
            }

            Path_List.InitiatePath();
            Game_Data_FromSave = new RMC_SaveFile_Information();

            
            if (Game_Data_FromSave._SafeFilePath == null ||Game_Data_FromSave._SafeFilePath is string  == false)
            {
                DefaulPath = Path_List.DefaultSaveFile_Path;
            }else
            {
                DefaulPath = Game_Data_FromSave._SafeFilePath; 
            }

        List<string> guardados = SerialiceGameData.Find_AllSaveFiles();
        if (guardados.Count > 0)
        {
            SerialiceGameData.Deserialice_GameDAta<RMC_SaveFile_Information>(guardados[0], Action_Deserialice);
        }

            ConfirmUpgrades();
            Pmanager.Arkhalis_HPStatus = ArkhalisHPStatus_AfterUpgrades ; 
            Pmanager.Ariamis_HPstatus = AriamisHPStatus_AfterUpgrades; 
        }

        #endregion

        #region Create_Object For Safe

        void ConfirmUpgrades()
        {
            //Agregar las confirmaciones boleanas de las upgrades primero y agregar cada if statement conforme se agreguen
            ArkhalisHPStatus_AfterUpgrades = _ScriptableObject_PlayerStats._Arkhalis_HP;
            AriamisHPStatus_AfterUpgrades = _ScriptableObject_PlayerStats._Ariamis_HP; 
        }

        public void SaveAndRegen()
        {
            Pmanager.Arkhalis_HPStatus = _ScriptableObject_PlayerStats._Arkhalis_HP; 
            Pmanager.Ariamis_HPstatus = _ScriptableObject_PlayerStats._Ariamis_HP; 
            SerialiceGameData.Serialize_GameData(Game_Data_FromSave);
        }


        static void  Deserialice(){
            //! NO TOQUIEN ESTA MIERDA, ESTA MIERDA ES SENSIBLE COMO RICK
            SerialiceGameData.Deserialice_GameDAta<RMC_SaveFile_Information>(DefaulPath,Action_Deserialice);

            ///
            ///  llamo A -> A{B} => Methodo C ()
        }

        static void  Action_Deserialice(RMC_SaveFile_Information data)
        {
            Game_Data_FromSave = data;
            DefaulPath = data._SafeFilePath;

        }

        static void _OnActivateWallJump(bool wallJump)
        {
            Game_Data_FromSave._WalljumpIsAllow = wallJump;
        }


        #endregion


        #region On_PurcheseObject

        public static void add_ToList_PurchaseItems(_ShopItem_ item)
        {
            Game_Data_FromSave.allPurcheseItem.Add(item);
        }
        #endregion
    }

}


