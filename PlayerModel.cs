using System;
using System.Collections.Generic;
using System.Text;

namespace CricStatUI
{
    public class PlayerModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Matches { get; set; }
        public float Runs { get; set; }
        public float Average { get; set; }
        public float Wickets { get; set; }
        public float Centuries { get; set; }
        public float Economy { get; set; }
    }
}
