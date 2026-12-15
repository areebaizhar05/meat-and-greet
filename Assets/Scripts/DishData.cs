using UnityEngine;

[CreateAssetMenu(fileName = "DishData", menuName = "Cafe/Dish Data")]
public class DishData : ScriptableObject
{
    [System.Serializable]
    public class Dish
    {
        public string dishName;
        public Sprite sprite;
        public int meatCost;   //for cooking wala part in kitchen
        public int payout;  //coins earned when the order is served correctly + you clean the table
    }

    public Dish[] dishes =
    {
        new Dish { dishName = "Dish 1", meatCost = 1, payout = 3 },
        new Dish { dishName = "Dish 2", meatCost = 2, payout = 5 },
        new Dish { dishName = "Dish 3", meatCost = 3, payout = 7 },
    };

    static DishData instance;
        
    //DishData.Get(2).sprite
    public static Dish Get(int index)
    {
        if (instance == null) instance = Resources.Load<DishData>("DishData");
        return instance.dishes[index];
    }
}