namespace Adapting.Core.Contents
{
    using System;
    using System.Collections.Generic;
    using Adapting.Common.Interfaces;

    /// <summary>
    /// Interfaz que define el comportamiento del servicio de repositorios que permite manipular
    /// los FileRepository registrados.
    /// </summary>
    public interface IRepositoryService : IService
    {
        /// <summary>
        /// Obtiene un <see type="FileRepository">FileRepository</see> a partir del nombre dado.
        /// </summary>
        /// <param name="name">Nombre del repositorio que se ha registrado.</param>
        /// <returns>El repositorio correspondiente a ese nombre o null si no hay ninguno.</returns>
        FileRepository GetRepository(string name);

        /// <summary>
        /// Añade un repositorio nuevo a la colección de repositorios interna.
        /// </summary>
        /// <param name="repository">Un repositorio.</param>
        void AddRepository(FileRepository repository);

        /// <summary>
        /// Determina si existe un fichero físico
        /// </summary>
        /// <param name="repositoryName">Repositorio donde buscar el fichero</param>
        /// <param name="id">Identificador del fichero</param>
        /// <returns></returns>
        bool ExistFile(string repositoryName, Guid id);

        /// <summary>
        /// Determina si existe un fichero físico
        /// </summary>
        /// <param name="repositoryName">Repositorio donde buscar el fichero</param>
        /// <param name="code">Código del fichero</param>
        /// <returns></returns>
        bool ExistFile(string repositoryName, string code);

        /// <summary>
        /// Elimina un fichero físico del repositorio.
        /// </summary>
        /// <param name="repositoryName">Nombre del repositorio donde buscar el fichero.</param>
        /// <param name="id">Identificador del fichero.</param>
        void DeleteFile(string repositoryName, Guid id);

        /// <summary>
        /// Obtiene todos los repositorios definidos en el sistema
        /// </summary>
        /// <returns>Colección indexada por nombre del repositorio.</returns>
        IDictionary<string, FileRepository> FindAllRepositories();
    }
}