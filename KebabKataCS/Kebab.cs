namespace KebabKataCS;

public class Kebab(params Ingredient[] ingredients)
{
    private List<Ingredient> _ingredients = ingredients.ToList();
    
    public bool IsVegatarian()
    {
        return _ingredients.All(ingredient => ingredient.IsVegatarian());
    }

    public bool IsPescetarian()
    {
        return _ingredients.All(ingredient => ingredient.IsPescetarian());
    }

    public Kebab DoubleCheese()
    {
        var result = new List<Ingredient>();
        
        foreach (var ingredient in _ingredients)
        {
            result.Add(ingredient);
            if ( ingredient.IsCheese())
            {
                result.Add(new Cheese());
                
            }
        }
        
        return new Kebab(result.ToArray());
    }

    public Kebab RemoveOnions()
    {
        new Kebab(_ingredients.RemoveAll(ingredient => ingredient is Onion)
    }
}