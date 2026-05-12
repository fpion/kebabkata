namespace KebabKataCS;

/**
 *   4 Sprints : Personnage par défaut client, une démo sur chaque sprint de 45 secondes sans lecture de code.
 *      A la fin de chaque sprint, une code review est faite par un autre développeur.
 *      Deux minutes de code review par sprint.
 *      Sprint 1 : Vendeur de Kebab, pouvoir dire si un kebab est végétarien
 *          Methode isVegatarian() = >Bool
 *              Pain salade tomate oignon boeuf
 *              Pain salade tomate oignon
 *          Methode sans Arguments
 *
 *      Sprint 3 
 *          Double cheese ==> Double tous les ingredients fromage
 *
 *  SImple de rajouter un Ingredient par contre rajouter une composante sur toutes les classes Ingredient
 *  Regarde pas l'ordre des ingredients
 *  Implementer une notion de recette (recette de base)
 *
 * Implementer un modele composite new Tomate(new Oignon(new Boeuf())) 
 */
public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void ShouldBeNotVegatarian()
    {   
        var Nonkebab = new Kebab(new Agneau(),new Salade());
        Assert.That(Nonkebab.IsVegatarian(), Is.False);
    }
    
    
    [Test]
    public void ShouldHaveAVegetarianIngredient()
    {
        var kebab = new Kebab(new Salade(),new Tomate());
        Assert.That(kebab.IsVegatarian());
       
    }
  
    [Test]
    public void ShouldNotHaveAPescetarianIngredient()
    {
        var kebab = new Kebab(new Salade(),new Tomate());
        Assert.That(kebab.IsPescetarian());
       
    }
    
    [Test]
    public void ShouldHaveAPescetarianIngredient()
    {
        var kebab = new Kebab(new Salade(),new Tomate(),new Fish());
        Assert.That(kebab.IsPescetarian(),Is.False);
       
    }
    
        
    [Test]
    public void ShouldHaveAPescetarianandVegetarianIngredient()
    {
        var kebab = new Kebab(new Salade(),new Tomate(),new Fish(),new Agneau());
        Assert.That(kebab.IsPescetarian(),Is.False);
        Assert.That(kebab.IsVegatarian(),Is.False);
       
    }
    
        
    [Test]
    public void ShouldCanBeDoubleCHeese()
    {
        var kebab = new Kebab(new Salade(),new Cheese(),new Tomate(),new Fish(),new Agneau());
        Assert.That(kebab.DoubleCheese(),Is.EquivalentTo(new Kebab(new Salade(),new Cheese(),new Cheese(),new Tomate(),new Fish(),new Agneau()).Ingredients));
       
    }
    
    
        
    [Test]
    public void ShouldCanRemoveOnion()
    {
        var kebab = new Kebab(new Salade(),new Cheese(),new Tomate(),new Onion(),new Fish(),new Agneau());
        Assert.That(kebab.RemoveOnions(),Is.EquivalentTo(new Kebab(new Salade(),new Cheese(),new Tomate(),new Fish(),new Agneau()).Ingredients));
       
    }
}