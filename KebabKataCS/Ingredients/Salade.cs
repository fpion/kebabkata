namespace KebabKataCS;

public class Salade :  Ingredient
{
    public bool IsVegatarian() => true;
    public bool IsPescetarian() => true;
    public bool IsCheese() => false;
}