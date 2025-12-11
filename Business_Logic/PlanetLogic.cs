﻿using Planeta.Model;
using DataAccessLayer;
using System.Linq;

namespace Planeta.Logic
{
    /// <summary>
    /// Бизнес-логика для работы с планетарными данными
    /// Содержит аналитические и диагностические функции
    /// Реализует принцип единственной ответственности - обработка сложной бизнес-логики
    /// </summary>
    public class PlanetLogic : IPlanetLogic
    {
        private readonly IRepository<Planet> _repository;

        /// <summary>
        /// Инициализирует новый экземпляр бизнес-логики с внедрением зависимости репозитория
        /// </summary>
        /// <param name="repository">Абстракция репозитория для работы с данными планет</param>
        public PlanetLogic(IRepository<Planet> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Создает новую планету с указанными параметрами и сохраняет в репозитории
        /// </summary>
        /// <param name="name">Уникальное название планеты</param>
        /// <param name="mass">Масса планеты в кг × 10^24</param>
        /// <param name="distance">Расстояние от Солнца в млн км</param>
        /// <param name="hasAtmosphere">Признак наличия атмосферы</param>
        /// <param name="planetType">Тип планеты (Terrestrial, Gas Giant, Ice Giant, etc.)</param>
        /// <returns>Созданный объект планеты с присвоенным идентификатором</returns>
        public Planet CreatePlanet(string name, decimal mass, decimal distance, bool hasAtmosphere, string planetType)
        {
            var planet = new Planet(0, name, mass, distance, hasAtmosphere, planetType);
            _repository.Add(planet);
            return planet;
        }

        /// <summary>
        /// Удаляет планету по указанному идентификатору
        /// </summary>
        /// <param name="id">Идентификатор планеты для удаления</param>
        /// <returns>True если удаление выполнено успешно, False если планета не найдена</returns>
        public bool DeletePlanet(int id)
        {
            var planet = GetPlanet(id);
            if (planet != null)
            {
                _repository.Delete(id);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Получает планету по уникальному идентификатору
        /// </summary>
        /// <param name="id">Идентификатор искомой планеты</param>
        /// <returns>Объект планеты или null если не найден</returns>
        public Planet GetPlanet(int id)
        {
            return _repository.ReadById(id);
        }

        /// <summary>
        /// Возвращает полную коллекцию всех планет в системе
        /// </summary>
        /// <returns>Перечисление всех объектов Planet</returns>
        public System.Collections.Generic.IEnumerable<Planet> GetAllPlanets()
        {
            return _repository.ReadAll();
        }

        /// <summary>
        /// Полностью обновляет данные планеты по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор обновляемой планеты</param>
        /// <param name="name">Новое название планеты</param>
        /// <param name="mass">Новая масса планеты</param>
        /// <param name="distance">Новое расстояние от Солнца</param>
        /// <param name="hasAtmosphere">Новое значение наличия атмосферы</param>
        /// <param name="planetType">Новый тип планеты</param>
        /// <returns>True если обновление выполнено успешно, False если планета не найдена</returns>
        public bool UpdatePlanet(int id, string name, decimal mass, decimal distance, bool hasAtmosphere, string planetType)
        {
            var planet = GetPlanet(id);
            if (planet != null)
            {
                planet.Name = name;
                planet.Mass = mass;
                planet.DistanceFromSun = distance;
                planet.HasAtmosphere = hasAtmosphere;
                planet.PlanetType = planetType;

                _repository.Update(planet);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Частично обновляет данные планеты, изменяя только указанные поля
        /// </summary>
        /// <param name="id">Идентификатор обновляемой планеты</param>
        /// <param name="name">Новое название (null если не изменять)</param>
        /// <param name="mass">Новая масса (null если не изменять)</param>
        /// <param name="distance">Новое расстояние (null если не изменять)</param>
        /// <param name="hasAtmosphere">Наличие атмосферы (null если не изменять)</param>
        /// <param name="planetType">Новый тип (null если не изменять)</param>
        /// <returns>True если обновление выполнено успешно, False если планета не найдена</returns>
        public bool UpdatePlanetPartial(int id, string name, decimal? mass, decimal? distance, bool? hasAtmosphere, string planetType)
        {
            var planet = GetPlanet(id);
            if (planet == null)
                return false;

            if (!string.IsNullOrEmpty(name))
                planet.Name = name;

            if (mass.HasValue)
                planet.Mass = mass.Value;

            if (distance.HasValue)
                planet.DistanceFromSun = distance.Value;

            if (hasAtmosphere.HasValue)
                planet.HasAtmosphere = hasAtmosphere.Value;

            if (!string.IsNullOrEmpty(planetType))
                planet.PlanetType = planetType;

            _repository.Update(planet);
            return true;
        }

        /// <summary>
        /// Группирует планеты по их типу для аналитических целей
        /// </summary>
        /// <returns>Словарь где ключ - тип планеты, значение - список планет этого типа</returns>
        public System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<Planet>> GroupPlanetsByType()
        {
            var planets = _repository.ReadAll();
            return planets.GroupBy(p => p.PlanetType)
                         .ToDictionary(g => g.Key, g => g.ToList());
        }

        /// <summary>
        /// Фильтрует планеты с атмосферой в заданном диапазоне расстояний от Солнца
        /// </summary>
        /// <param name="minDistance">Минимальное расстояние от Солнца в млн км</param>
        /// <param name="maxDistance">Максимальное расстояние от Солнца в млн км</param>
        /// <returns>Коллекция планет удовлетворяющих условиям фильтра</returns>
        public System.Collections.Generic.IEnumerable<Planet> GetPlanetsWithAtmosphereInRange(decimal minDistance, decimal maxDistance)
        {
            var planets = _repository.ReadAll();
            return planets.Where(p => p.HasAtmosphere &&
                                     p.DistanceFromSun >= minDistance &&
                                     p.DistanceFromSun <= maxDistance);
        }

        /// <summary>
        /// Выполняет нечеткий поиск планет по названию (регистронезависимый)
        /// </summary>
        /// <param name="searchTerm">Подстрока для поиска в названиях планет</param>
        /// <returns>Коллекция планет содержащих указанную подстроку в названии</returns>
        public System.Collections.Generic.IEnumerable<Planet> SearchPlanetsByName(string searchTerm)
        {
            var planets = _repository.ReadAll();
            return planets.Where(p => p.Name.ToLower().Contains(searchTerm.ToLower()));
        }

        /// <summary>
        /// Получает диагностическую информацию о конфигурации и доступности репозитория данных
        /// </summary>
        /// <returns>Объект RepositoryInfo с метаданными репозитория</returns>
        public RepositoryInfo GetRepositoryInfo()
        {
            var repositoryType = _repository.GetType();
            var isAvailable = false;

            if (_repository is DapperRepository<Planet> dapperRepo)
            {
                isAvailable = dapperRepo.TestConnection();
            }
            else
            {
                isAvailable = true;
            }

            var repositoryTypeEnum = _repository is DapperRepository<Planet> ?
                RepositoryType.Dapper : RepositoryType.EntityFramework;

            return new RepositoryInfo
            {
                TypeName = repositoryType.Name,
                FullName = repositoryType.FullName,
                IsAvailable = isAvailable,
                RepositoryType = repositoryTypeEnum
            };
        }

        /// <summary>
        /// Вычисляет комплексные статистические показатели по всей системе планет
        /// </summary>
        /// <returns>Объект PlanetStatistics с агрегированными данными для аналитики</returns>
        public PlanetStatistics GetPlanetStatistics()
        {
            var planets = _repository.ReadAll().ToList();
            var averageMass = planets.Any() ? planets.Average(p => p.Mass) : 0;
            var averageDistance = planets.Any() ? planets.Average(p => p.DistanceFromSun) : 0;

            var planetTypes = planets.GroupBy(p => p.PlanetType)
                                    .ToDictionary(g => g.Key, g => g.Count());

            return new PlanetStatistics
            {
                TotalPlanets = planets.Count,
                PlanetsWithAtmosphere = planets.Count(p => p.HasAtmosphere),
                AverageMass = averageMass,
                AverageDistance = averageDistance,
                PlanetTypes = planetTypes
            };
        }
    }
}
