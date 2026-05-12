namespace KebabKataCS;
public class Onion(Ingredient ingredient) : Ingredient(ingredient)
{
    private bool _vegetarian = true;
    
    
    public bool IsPescetarian() => true;
    public bool IsCheese() => false;
}