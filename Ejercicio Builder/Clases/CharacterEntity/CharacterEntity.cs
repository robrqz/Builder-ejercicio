using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Builder.Clases.CharacterEntity
{
    public class Character
    {
        protected string Name { get; set; }
        protected string ClassName { get; set; }
        protected int Level { get; set; }
        protected int HealthPoints { get; set; }
        protected int ManaPoints { get; set; }
        protected int DefencePoints { get; set; }
        protected int AttackPoints {  get; set; }
        protected List<string> Weapon { get; set; } 
        protected List<string> Skills { get; set; }

        public Character()
        {
            Weapon = new List<string>();
            Skills = new List<string>();
        }

        public string name => Name;
        public string classname => ClassName;
        public int level => Level;
        public int healthPoints => HealthPoints;
        public int manapoints => ManaPoints;
        public IReadOnlyList<string> weapons => Weapon;
        public IReadOnlyList<string> skills => Skills;


        internal void SetName(string name) => Name = name;
        internal void SetClass(string className) => ClassName = className;
        internal void SetLevel(int level) => Level = level;
        internal void SetStats(int hp, int mp, int df, int at)
        {
            HealthPoints = hp;
            ManaPoints = mp;
            DefencePoints = df;
            AttackPoints = at;
        }
        internal void SetWeapon(string weapon) => Weapon.Add(weapon);
        internal void SetSkill(string skill) => Skills.Add(skill);

        public string GetName() => Name;
        public string GetClassName() => ClassName;
        public int GetLevel() => Level;
        public int GetHealthPoints() => HealthPoints;
        public int GetManaPoints() => ManaPoints;
        public int GetAttackPoints() => AttackPoints;
        public int GetDefencePoints() => DefencePoints;
        public IReadOnlyList<string> GetWeapons() => Weapon.AsReadOnly();
        public IReadOnlyList<string> GetSkills() => Skills.AsReadOnly();
    }
}
