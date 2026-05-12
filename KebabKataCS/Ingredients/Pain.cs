namespace KebabKataCS;

public class Pain() : Ingredient()
{
    private bool _vegetarian = true;
    
    public override bool IsVegatarian()
    {
        return _vegetarian;
    }
    public bool IsPescetarian() => true;
    public bool IsCheese() => false;
}