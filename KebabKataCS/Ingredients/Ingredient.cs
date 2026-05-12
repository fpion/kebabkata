namespace KebabKataCS;

public abstract class Ingredient(Ingredient ingredient)
{
    bool _vegetarian = false;

    protected Ingredient() : this()
    {
        
    }


    public virtual bool IsVegatarian()
    {
        return _vegetarian && ingredient.IsVegatarian();
    }
  
    
}
