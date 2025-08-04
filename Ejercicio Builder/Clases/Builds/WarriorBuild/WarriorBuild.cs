using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ejercicio_Builder.Clases.Builds.CharacterBuildBase;
using Ejercicio_Builder.Clases.CharacterEntity;
using Ejercicio_Builder.Interface.ICharacterBuilder;

namespace Ejercicio_Builder.Clases.Builds.WarriorBuild
{
    public class WarriorBuilder : CharacterBuilderBase
    {
        public WarriorBuilder(Character character) : base(character) { }

        public override void SetClass(string className)
        {
            character.SetClass("Warrior");
            character.SetStats(100, 50, 50, 50);
        }
        public override void AddWeapon(string weapon)
        {
            character.SetWeapon(weapon);
        }
        public override void AddSkills(string skill)
        {
            character.SetSkill(skill);
        }
    }
}
