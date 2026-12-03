using UnityEngine;

public static class Objectives
{
    public enum levelObjectives
    {
        exploreForest1 = 100,
        drinkFlowers = 101,
        escape1 = 102,
        exploreForest2 = 200,
        learnToSing = 201,
        getPartner = 202,
        leave1 = 202,
        findHome = 300,
        getHerbs = 400,
        leave2 = 401,
        getPartner2 = 500
    };


    public static string[][] levelDescriptions = new string[][]
    {
        new[] {"SEM LEVEL"},
        new[] {"Explore a floresta", "Beba do néctar de 5 flores","Escape pela clareira"},
        new[] {"Explore a floresta","Aprenda a cantar", "Consiga uma parceira", "Saia pela clareira"},
        new[] {"Encontre um ninho vazio"},
        new[] {"Colete uma erva medicinal", "Saia pela clareira"},
        new[] {"Consiga uma parceira"}
    };
}
