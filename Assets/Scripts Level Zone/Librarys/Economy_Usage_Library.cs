using UnityEngine;
using RMC.Player_Interaction.ThePlayerGeneralManager;
using System;
namespace Ink_In_Dreams_Interactive.Economy
{
    [System.Serializable]
    public struct _ShopItem_
    {
        public float price; 
        public bool _IsAlrearyPurchase; 
        public string _ShopNPC_Name; 
    }
    class Economy_DataDrive
    {
        public bool Return_IfPurchese(_ShopItem_ item, float Playermoney)
        {

            if (item.price > Playermoney)
            {
                return false;
            }
            else
            {
                Playermoney -= item.price;
                return true;
            }
            
        }
        /// <summary>
        /// Recive un Argumento Methodo bajo la formula de:
        ///     () => Method(arg, arg , arg...)
        ///  siendo arg el argumento exige la funcion
        /// </summary>
        /// <param name="Return_IfPurchase"></param>
        /// <param name="Playermoney"></param>
        public void AddToList(Func<bool> Return_IfPurchase, float Playermoney, _ShopItem_ item_) 
        {
            RMC_ThePlayerGeneralManager GeneralManager = UnityEngine.Object.FindAnyObjectByType<RMC_ThePlayerGeneralManager>();
            
            if (!Return_IfPurchase())
            {
                return; 
            } else 
            {
                GeneralManager.add_ToList_PurchaseItems(item_);
               //Terminar la interaccion en orden de: La funcion da un valor, el Valor se confirma, de ser el caso correcto entonces agrega a la lista de objetos comprados, caso contrario continua en linea recta.
            }
        }
    }
}
