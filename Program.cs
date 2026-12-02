namespace CharacterInventory;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. itemNames
        2. itemQuantities
        3. itemValues
    
    Donner une valeur pour 4 élements dans chacun de ses tableaux
    S'assurer que les valeurs soient ordonnées pour en faire des tableaux parallèles
    Afficher tout l'inventaire
    Calculer le nombre total d'éléments dans l'inventaire
    Calculer la valeur totale de l'inventaire en pièces d'or (basé sur le 3e tableau)
    Afficher le nom de l'élément le plus cher de l'inventaire
 */
class Program
{
    static void Main(string[] args)
    {
        string[] itemNames = { "Master Sword", "Dragon's Dogma", "Potion", "Glamburger" };
        int[] itemQuantities = { 1, 1, 12, 4 };
        int[] itemValues = { 100000, 1000, 10, 300 };
        int totalItems = 0;
        int mostExpensiveItemIndex = 0;
        int totalQuantities = 0;
        int totalValue = 0;
        for (int i = 0; i < itemNames.Length; i++)
        {
            Console.Write(itemNames[i] + " (" + itemQuantities[i].ToString() + "): " + itemValues[i].ToString() + " PO");
            totalItems += itemQuantities[i];
            totalValue += (itemValues[i] * itemQuantities[i]);

            if (itemValues[i] > itemValues[mostExpensiveItemIndex])
            {
                mostExpensiveItemIndex = i;
            }
        }

        Console.WriteLine("\nnombre total d'éléments : " + totalQuantities.ToString());
        Console.WriteLine("Valeur totale de l'inventaire : " + totalValue.ToString() + " pièces d'or");
        Console.WriteLine("Elément le plus cher : " + itemNames[mostExpensiveItemIndex] + " (" + itemValues[mostExpensiveItemIndex].ToString() + ")");
    }
}