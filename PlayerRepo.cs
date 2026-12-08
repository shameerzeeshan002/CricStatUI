using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CricStatUI
{
    public class PlayerRepo
    {
        private readonly string FilePath =
            Path.Combine(AppContext.BaseDirectory, "players.txt");

        public List<PlayerModel> GetPlayers()
        {
            if (!File.Exists(FilePath))
                File.WriteAllLines(FilePath, new[]
                {
                    "1,Babar Azam,120,5800,56.5,19,0,0",
                    "2,Shaheen Afridi,60,300,10.2,0,110,5.4",
                    "3,Virat Kohli,270,13900,58.1,50,5,6.2",
                    "4,Joe Root,160,6500,50.3,16,25,5.8"
                });

            return File.ReadAllLines(FilePath)
                .Where(line => line.Trim() != "")
                .Select(line => line.Split(','))
                .Select(p => new PlayerModel
                {
                    Id = int.Parse(p[0]),
                    Name = p[1],
                    Matches = int.Parse(p[2]),
                    Runs = float.Parse(p[3]),
                    Average = float.Parse(p[4]),
                    Centuries = float.Parse(p[5]),
                    Wickets = float.Parse(p[6]),
                    Economy = float.Parse(p[7])
                }).ToList();
        }

        public void Add(PlayerModel player)
        {
            var list = GetPlayers();
            player.Id = list.Count == 0 ? 1 : list.Max(x => x.Id) + 1;
            list.Add(player);
            Save(list);
        }

        public void Update(PlayerModel player)
        {
            var list = GetPlayers();
            int i = list.FindIndex(x => x.Id == player.Id);
            if (i >= 0) list[i] = player;
            Save(list);
        }

        public void Delete(PlayerModel player)
        {
            var list = GetPlayers();
            list.RemoveAll(x => x.Id == player.Id);
            Save(list);
        }

        private void Save(List<PlayerModel> list)
        {
            File.WriteAllLines(FilePath, list.Select(x =>
                $"{x.Id},{x.Name.Replace(",", " ")},{x.Matches},{x.Runs},{x.Average},{x.Centuries},{x.Wickets},{x.Economy}"));
        }
    }
}