using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ejercicio_Builder.Clases.CharacterEntity;

namespace Ejercicio_Builder.Interface.ICharacterBuilder
{
    public interface ICharacterBuilder
    {
        void SetName(string name);
        void SetLevel(int level);
        void SetClass(string className);
        //void SetStats(int hp, int mp, int df, int at);
        void AddWeapon(string weapon);
        void AddSkills(string skill);

        Character Build();
    }
}
