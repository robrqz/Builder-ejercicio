using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ejercicio_Builder.Clases.CharacterEntity;
using Ejercicio_Builder.Interface.ICharacterBuilder;

namespace Ejercicio_Builder.Clases.Builds.CharacterBuildBase
{
    public abstract class CharacterBuilderBase : ICharacterBuilder
    {
        public readonly Character character;

        public CharacterBuilderBase(Character character)
        {
            this.character = character;
        }
        public virtual void SetName(string name) => character.SetName(name);
        public abstract void SetClass(string className); 
        public virtual void SetLevel(int level)
        {
            string className = character.GetClassName();

            int previousLevel = character.GetLevel();
            int levelDifference = level - previousLevel;

            if(levelDifference < 0)
                throw new InvalidOperationException("El nivel no puede disminuir.");

            character.SetLevel(level);

            
            int currentHP = character.GetHealthPoints();
            int currentMP = character.GetManaPoints();
            int cuerrentDF = character.GetDefencePoints();
            int currentAT = character.GetAttackPoints();

            if (className == "Warrior")
            {
                int hpBoost = levelDifference * 15;
                int mpBoost = levelDifference * 15;
                int dfBoost = levelDifference * 15;
                int atBoost = levelDifference * 15;
                character.SetStats(currentHP + hpBoost, currentMP + mpBoost, currentAT + atBoost, cuerrentDF + dfBoost);
            }

            if (className == "Wizard")
            {
                int hpBoost = levelDifference * 15;
                int mpBoost = levelDifference * 15;
                int dfBoost = levelDifference * 15;
                int atBoost = levelDifference * 15;

                character.SetStats(currentHP + hpBoost, currentMP + mpBoost, currentAT + atBoost, cuerrentDF + dfBoost);
            }
        }
        public virtual void AddWeapon(string weapon) => character.SetWeapon(weapon);
        public virtual void AddSkills(string skill) => character.SetSkill(skill);

        public Character Build() => character;
    }


}
