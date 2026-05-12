namespace KebabKataCS;

public class Cheese(Ingredient ingredient) : Ingredient(ingredient)
{
    private bool _vegetarian = true;
    
    
    public bool IsPescetarian() => true;
    public bool IsCheese() => false;
}