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
    // Pain , Salde, tomate , oignnons, piment, Fromage, Boeuf, COruer de boeuf , foie agneau, agneau, poisson 
}