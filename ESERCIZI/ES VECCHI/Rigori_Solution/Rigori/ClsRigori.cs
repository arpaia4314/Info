using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rigori
{
    internal class ClsRigori
    {
        static Random RigoriRandom = new Random();
        public static void InizializzaSquadra(char[] sq)
        {
            for (int i = 0; i < sq.Length; i++)
                sq[i] = 'X';
        }
        public static void Gioca(int nturno, char[] sq1, char[] sq2, ref int p1, ref int p2)
        {
            p1 += TiriSquadra(sq1);
            p2 += TiriSquadra(sq2);
        }

        private static int TiriSquadra(char[] sq)
        {
            int puntiTurno = 0;
            for (int i = 0; i < sq.Length; i++)
            {
                int tiro = RigoriRandom.Next(3);
                switch (tiro)
                {
                    case 0:
                        sq[i] = 'F';
                        puntiTurno--;
                        break;
                    case 1:
                        sq[i] = 'G';
                        puntiTurno++;
                        break;
                    case 2:
                        sq[i] = 'P';
                        break;
                    default:
                        break;
                }
            }
            return puntiTurno;
        }
    }
}
