namespace KebabKataCS;

public class Fish(Ingredient ingredient) : Ingredient(ingredient)
{
    private bool _vegetarian = false;
    
    
    public bool IsPescetarian() => true;
    public bool IsCheese() => false;
}