using AutoMapper;
using SoccerApi.DtoLayer.Dtos.FixtureDto;
using SoccerApi.DtoLayer.Dtos.MatchEventDto;
using SoccerApi.DtoLayer.Dtos.MatchStatDto;
using SoccerApi.DtoLayer.Dtos.PlayerDto;
using SoccerApi.DtoLayer.Dtos.SeasonDto;
using SoccerApi.DtoLayer.Dtos.TeamDto;
using SoccerApi.DtoLayer.Dtos.WeekDto;
using SoccerApi.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.BusınessLayer.Mapping
{
    public class GeneralMapping:Profile
    {
        public GeneralMapping()
        {

            CreateMap<Season, ResultSeasonDto>().ReverseMap();
            CreateMap<Season, CreateSeasonDto>().ReverseMap();
            CreateMap<Season, UpdateSeasonDto>().ReverseMap();
            CreateMap<Season, GetByIdSeasonDto>().ReverseMap();

            CreateMap<Week, ResultWeekDto>()
                        .ForMember(dest => dest.SeasonName, opt => opt.MapFrom(src => src.Season.Name))
                        .ReverseMap();
            CreateMap<Week, CreateWeekDto>().ReverseMap();
            CreateMap<Week, UpdateWeekDto>().ReverseMap();
            CreateMap<Week, GetByIdWeekDto>().ReverseMap();

            CreateMap<Team, ResultTeamDto>().ReverseMap();
            CreateMap<Team, CreateTeamDto>().ReverseMap();
            CreateMap<Team, UpdateTeamDto>().ReverseMap();
            CreateMap<Team, GetByIdTeamDto>().ReverseMap();

            CreateMap<Player, ResultPlayerDto>()
                    .ForMember(dest => dest.TeamName, opt => opt.MapFrom(src => src.Team.Name))
                    .ReverseMap();
            CreateMap<Player, CreatePlayerDto>().ReverseMap();
            CreateMap<Player, UpdatePlayerDto>().ReverseMap();
            CreateMap<Player, GetByIdPlayerDto>().ReverseMap();

            CreateMap<Fixture, ResultFixtureDto>()
                     .ForMember(dest => dest.HomeTeamName, opt => opt.MapFrom(src => src.HomeTeam.Name))
                     .ForMember(dest => dest.HomeTeamLogo, opt => opt.MapFrom(src => src.HomeTeam.LogoUrl))
                     .ForMember(dest => dest.AwayTeamName, opt => opt.MapFrom(src => src.AwayTeam.Name))
                     .ForMember(dest => dest.AwayTeamLogo, opt => opt.MapFrom(src => src.AwayTeam.LogoUrl))
                     .ReverseMap();
            CreateMap<Fixture, CreateFixtureDto>().ReverseMap();
            CreateMap<Fixture, UpdateFixtureDto>().ReverseMap();
            CreateMap<Fixture, GetByIdFixtureDto>()
                    .ForMember(dest => dest.HomeTeamName, opt => opt.MapFrom(src => src.HomeTeam.Name))
                    .ForMember(dest => dest.HomeTeamLogo, opt => opt.MapFrom(src => src.HomeTeam.LogoUrl))
                    .ForMember(dest => dest.AwayTeamName, opt => opt.MapFrom(src => src.AwayTeam.Name))
                    .ForMember(dest => dest.AwayTeamLogo, opt => opt.MapFrom(src => src.AwayTeam.LogoUrl))
                    .ForMember(dest => dest.MatchEvents, opt => opt.MapFrom(src => src.MatchEvents))
                    .ForMember(dest => dest.MatchStat, opt => opt.MapFrom(src => src.MatchStat))
                    .ReverseMap();

            CreateMap<MatchEvent, ResultMatchEventDto>()
                .ForMember(dest => dest.PlayerName, opt => opt.MapFrom(src => src.Player.FullName))
                .ForMember(dest => dest.HomeTeamName, opt => opt.MapFrom(src => src.Fixture.HomeTeam.Name))
                .ForMember(dest => dest.AwayTeamName, opt => opt.MapFrom(src => src.Fixture.AwayTeam.Name))
                .ReverseMap();
            CreateMap<MatchEvent, CreateMatchEventDto>().ReverseMap();
            CreateMap<MatchEvent, UpdateMatchEventDto>().ReverseMap();
            CreateMap<MatchEvent, GetByIdMatchEventDto>().ReverseMap();

            CreateMap<MatchStat, ResultMatchStatDto>()
                .ForMember(dest => dest.HomeTeamName, opt => opt.MapFrom(src => src.Fixture.HomeTeam.Name))
                .ForMember(dest => dest.AwayTeamName, opt => opt.MapFrom(src => src.Fixture.AwayTeam.Name))
                .ReverseMap();
            CreateMap<MatchStat, CreateMatchStatDto>().ReverseMap();
            CreateMap<MatchStat, UpdateMatchStatDto>().ReverseMap();
            CreateMap<MatchStat, GetByIdMatchStatDto>().ReverseMap();

        }
    }
}
