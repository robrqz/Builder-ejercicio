using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ejercicio_Builder.Clases.CharacterEntity;
using Ejercicio_Builder.Interface.ICharacterBuilder;

namespace Ejercicio_Builder.Clases.CharacterDirector
{
    public class CharacterDirector
    {
        private readonly ICharacterBuilder _builder;

        public CharacterDirector(ICharacterBuilder builder)
        {
            _builder = builder;
        }
        //1, health points 2: mana points 3: defensa 4: ataque
        public void Construct1Warrior(ICharacterBuilder builder)
        {
            builder.SetName("Manolo");
            builder.SetClass("Warrior");
            builder.SetLevel(10);
            builder.AddWeapon("Espada");
            builder.AddWeapon("Escudo");
            builder.AddSkills("Ataque poderoso");
            builder.AddSkills("Bloqueo");
        }
        public void Construct2Warrior(ICharacterBuilder builder)
        {
            builder.SetName("Phil");
            builder.SetClass("Warrior");
            builder.SetLevel(40);
            builder.AddWeapon("Espada de diamante");
            builder.AddWeapon("Escudo de esmeralda");
            builder.AddSkills("Ataque poderoso");
            builder.AddSkills("Bloqueo");
            builder.AddSkills("Ataque combinado");
        }

        public void ConstructWizard(ICharacterBuilder builder)
        {
            builder.SetName("Manolito");
            builder.SetClass("Wizard");
            builder.SetLevel(8);
            builder.AddWeapon("Vara");
            builder.AddWeapon("Poscion Veneno");
            builder.AddWeapon("Poscion Fuego");
            builder.AddWeapon("Poscion Electricidad");
            builder.AddSkills("Lanzar una poscion");
            builder.AddSkills("Liberar mana con la vara");
        }
    }
}
