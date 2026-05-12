namespace KebabKataCS;

public class Kebab(params Ingredient[] ingredients)
{
    public readonly Ingredient[] Ingredients = ingredients;
    public bool IsVegatarian()
    {
        return Ingredients.All(ingredient => ingredient.IsVegatarian());
    }

    public bool IsPescetarian()
    {
        return Ingredients.All(ingredient => ingredient.IsPescetarian());
    }

    public Kebab DoubleCheese()
    {
        var result = new List<Ingredient>();
        
        foreach (var ingredient in Ingredients)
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
        throw new NotImplementedException();
    }
}