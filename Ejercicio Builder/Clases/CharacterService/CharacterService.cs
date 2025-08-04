using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ejercicio_Builder.Clases.CharacterEntity;
using Ejercicio_Builder.Interface.ICharacterBuilder;

namespace Ejercicio_Builder.Clases.CharacterService
{
    public class CharacterService 
    {
        public void ShowInfo(Character character)
        {
            Console.WriteLine("===== RESUMEN DEL PERSONAJE =====");
            Console.WriteLine($"Nombre: {character.GetName()}");
            Console.WriteLine($"Clase: {character.GetClassName()}");
            Console.WriteLine($"Nivel: {character.GetLevel()}");
            Console.WriteLine($"Puntos de Vida: {character.GetHealthPoints()}");
            Console.WriteLine($"Puntos de Maná: {character.GetManaPoints()}");
            Console.WriteLine($"Ataque: {character.GetAttackPoints()}");
            Console.WriteLine($"Defensa: {character.GetDefencePoints()}");

            Console.WriteLine("Weapons:");
            foreach (var arma in character.GetWeapons())
                Console.WriteLine($" - {arma}");

            Console.WriteLine("Skills:");
            foreach (var habilidad in character.GetSkills())
                Console.WriteLine($" - {habilidad}");
            Console.WriteLine("--------------------------------------");
        }
    }
}
