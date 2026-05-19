using SoccerApi.BusınessLayer.Abstract;
using SoccerApi.DataAccessLayer.Abstract;
using SoccerApi.DtoLayer.Dtos.StandingsDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SoccerApi.EntityLayer.Entities.Enum;

namespace SoccerApi.BusınessLayer.Concrete
{

    public class StandingsManager : IStandingsService
    {
        private readonly IFixtureDal _fixtureDal;

        public StandingsManager(IFixtureDal fixtureDal)
        {
            _fixtureDal = fixtureDal;
        }

        public async Task<List<StandingsDto>> GetStandingsAsync()
        {
            var fixtures = await _fixtureDal.GetFixturesWithDetailsAsync();
            var completedFixtures = fixtures.Where(f => f.Status == MatchStatus.Completed).ToList();

            var teams = completedFixtures
                .SelectMany(f => new[] { f.HomeTeam, f.AwayTeam })
                .DistinctBy(t => t.TeamId)
                .ToList();

            var standings = new List<StandingsDto>();

            foreach (var team in teams)
            {
                var homeFixtures = completedFixtures.Where(f => f.HomeTeamId == team.TeamId).ToList();
                var awayFixtures = completedFixtures.Where(f => f.AwayTeamId == team.TeamId).ToList();

                var won = homeFixtures.Count(f => f.HomeScoreFT > f.AwayScoreFT) +
                          awayFixtures.Count(f => f.AwayScoreFT > f.HomeScoreFT);

                var drawn = homeFixtures.Count(f => f.HomeScoreFT == f.AwayScoreFT) +
                            awayFixtures.Count(f => f.AwayScoreFT == f.HomeScoreFT);

                var lost = homeFixtures.Count(f => f.HomeScoreFT < f.AwayScoreFT) +
                           awayFixtures.Count(f => f.AwayScoreFT < f.HomeScoreFT);

                var goalsFor = homeFixtures.Sum(f => f.HomeScoreFT ?? 0) +
                               awayFixtures.Sum(f => f.AwayScoreFT ?? 0);

                var goalsAgainst = homeFixtures.Sum(f => f.AwayScoreFT ?? 0) +
                                   awayFixtures.Sum(f => f.HomeScoreFT ?? 0);

                
                var last5 = completedFixtures
                    .Where(f => f.HomeTeamId == team.TeamId || f.AwayTeamId == team.TeamId)
                    .OrderByDescending(f => f.MatchDate)
                    .Take(5)
                    .Select(f =>
                    {
                        if (f.HomeTeamId == team.TeamId)
                            return f.HomeScoreFT > f.AwayScoreFT ? "W" : f.HomeScoreFT == f.AwayScoreFT ? "D" : "L";
                        else
                            return f.AwayScoreFT > f.HomeScoreFT ? "W" : f.AwayScoreFT == f.HomeScoreFT ? "D" : "L";
                    })
                    .ToList();

                standings.Add(new StandingsDto
                {
                    TeamId = team.TeamId,
                    TeamName = team.Name,
                    TeamLogo = team.LogoUrl,
                    Played = homeFixtures.Count + awayFixtures.Count,
                    Won = won,
                    Drawn = drawn,
                    Lost = lost,
                    GoalsFor = goalsFor,
                    GoalsAgainst = goalsAgainst,
                    GoalDifference = goalsFor - goalsAgainst,
                    Points = (won * 3) + drawn,
                    Last5 = last5
                });
            }

            return standings
                .OrderByDescending(s => s.Points)
                .ThenByDescending(s => s.GoalDifference)
                .ThenByDescending(s => s.GoalsFor)
                .ToList();
        }
    }
}
