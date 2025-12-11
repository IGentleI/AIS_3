﻿using Planeta.Model;
using System.Collections.Generic;

namespace Planeta.Logic
{
    /// <summary>
    /// Определяет контракт для бизнес-логики работы с планетами
    /// Реализует принцип разделения интерфейсов (Interface Segregation) - предоставляет только необходимые методы
    /// Содержит полный набор операций для управления планетарными данными
    /// </summary>
    public interface IPlanetLogic
    {
        /// <summary>
        /// Создает новую планету с указанными параметрами и сохраняет в репозитории
        /// </summary>
        /// <param name="name">Уникальное название планеты</param>
        /// <param name="mass">Масса планеты в кг × 10^24</param>
        /// <param name="distance">Расстояние от Солнца в млн км</param>
        /// <param name="hasAtmosphere">Признак наличия атмосферы</param>
        /// <param name="planetType">Тип планеты (Terrestrial, Gas Giant, Ice Giant, etc.)</param>
        /// <returns>Созданный объект планеты с присвоенным идентификатором</returns>
        Planet CreatePlanet(string name, decimal mass, decimal distance, bool hasAtmosphere, string planetType);

        /// <summary>
        /// Удаляет планету по указанному идентификатору
        /// </summary>
        /// <param name="id">Идентификатор планеты для удаления</param>
        /// <returns>True если удаление выполнено успешно, False если планета не найдена</returns>
        bool DeletePlanet(int id);

        /// <summary>
        /// Получает планету по уникальному идентификатору
        /// </summary>
        /// <param name="id">Идентификатор искомой планеты</param>
        /// <returns>Объект планеты или null если не найден</returns>
        Planet GetPlanet(int id);

        /// <summary>
        /// Возвращает полную коллекцию всех планет в системе
        /// </summary>
        /// <returns>Перечисление всех объектов Planet</returns>
        IEnumerable<Planet> GetAllPlanets();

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
        bool UpdatePlanet(int id, string name, decimal mass, decimal distance, bool hasAtmosphere, string planetType);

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
        bool UpdatePlanetPartial(int id, string name, decimal? mass, decimal? distance, bool? hasAtmosphere, string planetType);

        /// <summary>
        /// Группирует планеты по их типу для аналитических целей
        /// </summary>
        /// <returns>Словарь где ключ - тип планеты, значение - список планет этого типа</returns>
        Dictionary<string, List<Planet>> GroupPlanetsByType();

        /// <summary>
        /// Фильтрует планеты с атмосферой в заданном диапазоне расстояний от Солнца
        /// </summary>
        /// <param name="minDistance">Минимальное расстояние от Солнца в млн км</param>
        /// <param name="maxDistance">Максимальное расстояние от Солнца в млн км</param>
        /// <returns>Коллекция планет удовлетворяющих условиям фильтра</returns>
        IEnumerable<Planet> GetPlanetsWithAtmosphereInRange(decimal minDistance, decimal maxDistance);

        /// <summary>
        /// Выполняет нечеткий поиск планет по названию (регистронезависимый)
        /// </summary>
        /// <param name="searchTerm">Подстрока для поиска в названиях планет</param>
        /// <returns>Коллекция планет содержащих указанную подстроку в названии</returns>
        IEnumerable<Planet> SearchPlanetsByName(string searchTerm);

        /// <summary>
        /// Вычисляет комплексную статистику по всем планетам системы
        /// </summary>
        /// <returns>Объект PlanetStatistics с агрегированными данными</returns>
        PlanetStatistics GetPlanetStatistics();

        /// <summary>
        /// Получает диагностическую информацию о используемом репозитории данных
        /// </summary>
        /// <returns>Объект RepositoryInfo с метаданными репозитория</returns>
        RepositoryInfo GetRepositoryInfo();
    }
}
