using System;
using Ejercicio_Builder.Clases.Builds.WarriorBuild;
using Ejercicio_Builder.Clases.Builds.WizardBuild;
using Ejercicio_Builder.Clases.CharacterDirector;
using Ejercicio_Builder.Clases.CharacterEntity;
using Ejercicio_Builder.Clases.CharacterService;
using Ejercicio_Builder.Interface.ICharacterBuilder;
using Microsoft.Extensions.DependencyInjection;

public class Program
{
    static void Main()
    {
        var serviceCollection = new ServiceCollection();

        serviceCollection.AddTransient<Character>();
        serviceCollection.AddScoped<CharacterService>();

        var serviceProvider = serviceCollection.BuildServiceProvider();
        var characterService = serviceProvider.GetRequiredService<CharacterService>();

        //warrior 1
        var warriorCharacter1 = serviceProvider.GetRequiredService<Character>();
        var warriorBuilder1 = new WarriorBuilder(warriorCharacter1);
        var warriorDirector1 = new CharacterDirector(warriorBuilder1);

        warriorDirector1.Construct1Warrior(warriorBuilder1);
        characterService.ShowInfo(warriorBuilder1.Build());

        //warrior 2
        var warriorCharacter2 = serviceProvider.GetRequiredService<Character>();
        var warriorBuilder2 = new WarriorBuilder(warriorCharacter2);
        var warriorDirector2 = new CharacterDirector(warriorBuilder2);

        warriorDirector2.Construct2Warrior(warriorBuilder2);
        characterService.ShowInfo(warriorBuilder2.Build());

        //wizard
        var wizardCharacter = serviceProvider.GetRequiredService<Character>();
        var wizardBuilder = new WizardBuilder(wizardCharacter);
        var wizardDirector = new CharacterDirector(wizardBuilder);

        wizardDirector.ConstructWizard(wizardBuilder);
        characterService.ShowInfo(wizardBuilder.Build());

        Console.ReadKey();

    }
}