// <copyright file="BaseRepository.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-06-05</date>
// <summary>Base Repository</summary>

namespace Adapting.Common.Data
{
    using System;
    using Events;

    /// <summary>
    /// Base repository form common tasks.
    /// </summary>
    /// <typeparam name="T">Any object.</typeparam>
    public abstract class BaseRepository<T> : BaseRepository
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public abstract class BaseRepository
    {
        /// <summary>
        /// 
        /// </summary>
        public static event EventHandler<DeleteEventArgs> BeforeDeletingEntity;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="e"></param>
        public void OnBeforeDeletingEntity(object entity, DeleteEventArgs e)
        {
            if (BeforeDeletingEntity != null)
            {
                BeforeDeletingEntity(entity, e);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public static event EventHandler<SaveContentEventArgs> AfterSavingContent;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="e"></param>
        public void OnAfterSavingContent(object content, SaveContentEventArgs e)
        {
            if (AfterSavingContent != null)
            {
                AfterSavingContent(content, e);
            }
        }

    }

}