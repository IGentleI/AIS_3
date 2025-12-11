﻿using Ninject.Modules;
using DataAccessLayer;
using Planeta.Logic;
using Planeta.Model;

namespace Planeta.DIModule
{
    /// <summary>
    /// Модуль конфигурации Ninject для регистрации зависимостей
    /// Реализует принцип инверсии управления (IoC) - централизованное управление зависимостями
    /// Соответствует принципу единственной ответственности - только конфигурация DI контейнера
    /// </summary>
    public class NinjectConfigModule : NinjectModule
    {
        /// <summary>
        /// Загружает привязки зависимостей в контейнер Ninject
        /// Определяет жизненные циклы объектов и связи между абстракциями и реализациями
        /// </summary>
        public override void Load()
        {
            // Основные зависимости
            Bind<IRepository<Planet>>().To<DapperRepository<Planet>>().InSingletonScope();
            Bind<IPlanetLogic>().To<PlanetLogic>().InSingletonScope();
            Bind<IPlanetService>().To<PlanetService>().InSingletonScope();

            // Дополнительные зависимости для разных сценариев
            // Bind<IRepository<Planet>>().To<EntityRepository<Planet>>().InSingletonScope();
        }
    }
}
