namespace KebabKataCS;

public class Agneau(Ingredient ingredient) : Ingredient(ingredient)
{
    private bool _vegetarian = false;
    
    
    public bool IsPescetarian() => true;
    public bool IsCheese() => false;
}