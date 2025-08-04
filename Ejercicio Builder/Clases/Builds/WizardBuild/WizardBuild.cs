using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ejercicio_Builder.Clases.Builds.CharacterBuildBase;
using Ejercicio_Builder.Clases.CharacterEntity;

namespace Ejercicio_Builder.Clases.Builds.WizardBuild
{
    public class WizardBuilder : CharacterBuilderBase
    {
        public WizardBuilder(Character character) : base(character) { }
        public override void SetClass(string className)
        {
            character.SetClass("Wizard");
            character.SetStats(100, 60, 30, 60);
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
