using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator;
using Dynatello.Builders;

namespace Dynatello.Handlers;

/// <summary>
/// Contains static extension methods for creating <see cref="IRequestHandler{T, TArg}"/>.
/// </summary>
public static class TableAccessExtensions
{
    extension<T, TArg, TReferences, TArgumentReferences>(
        ITableAccess<T, TArg, TReferences, TArgumentReferences> item
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
        where TArg : notnull
        where T : notnull
    {
        /// <summary>
        /// Creates a <see cref="QueryRequest"/> based <see cref="IRequestHandler{T, TArg}"/> from an <see cref="IRequestBuilder{TArg, TRequest}"/>.
        /// </summary>
        public IRequestHandler<TArg, IReadOnlyList<T>> ToQueryRequestHandler(
            Func<
                IRequestBuilderFactory<T, TArg, TReferences, TArgumentReferences>,
                IRequestBuilder<TArg, QueryRequest>
            > requestBuilderSelector,
            Action<HandlerOptions> configure
        )
        {
            var options = new HandlerOptions();
            configure(options);
            return new QueryRequestHandler<TArg, T>(
                options,
                requestBuilderSelector(item.ToRequestBuilderFactory()).Build,
                item.Marshaller.Unmarshall
            );
        }

        /// <summary>
        /// Creates a <see cref="QueryRequest"/> based <see cref="IRequestHandler{T, TArg}"/> from an <see cref="IRequestBuilder{TArg, TRequest}"/>.
        /// </summary>
        public IRequestHandler<TArg, IReadOnlyList<T>> ToQueryRequestHandler(
            Func<
                IRequestBuilderFactory<T, TArg, TReferences, TArgumentReferences>,
                IRequestBuilder<TArg, QueryRequest>
            > requestBuilderSelector
        )
        {
            return new QueryRequestHandler<TArg, T>(
                new HandlerOptions(),
                requestBuilderSelector(item.ToRequestBuilderFactory()).Build,
                item.Marshaller.Unmarshall
            );
        }

        /// <summary>
        /// Creates a <see cref="UpdateItemRequest"/> based <see cref="IRequestHandler{T, TArg}"/> from an <see cref="IRequestBuilder{TArg, TRequest}"/>.
        /// </summary>
        public IRequestHandler<TArg, T?> ToUpdateRequestHandler(
            Func<
                IRequestBuilderFactory<T, TArg, TReferences, TArgumentReferences>,
                IRequestBuilder<TArg, UpdateItemRequest>
            > requestBuilderSelector,
            Action<HandlerOptions> configure
        )
        {
            var options = new HandlerOptions();
            configure(options);

            return new UpdateRequestHandler<TArg, T>(
                options,
                requestBuilderSelector(item.ToRequestBuilderFactory()).Build,
                item.Marshaller.Unmarshall
            );
        }

        /// <summary>
        /// Creates a <see cref="UpdateItemRequest"/> based <see cref="IRequestHandler{T, TArg}"/> from an <see cref="IRequestBuilder{TArg, TRequest}"/>.
        /// </summary>
        public IRequestHandler<TArg, T?> ToUpdateRequestHandler(
            Func<
                IRequestBuilderFactory<T, TArg, TReferences, TArgumentReferences>,
                IRequestBuilder<TArg, UpdateItemRequest>
            > requestBuilderSelector
        )
        {
            return new UpdateRequestHandler<TArg, T>(
                new HandlerOptions(),
                requestBuilderSelector(item.ToRequestBuilderFactory()).Build,
                item.Marshaller.Unmarshall
            );
        }

        /// <summary>
        /// Creates a <see cref="PutItemRequest"/> based <see cref="IRequestHandler{T, TArg}"/> from an <see cref="IRequestBuilder{TArg, TRequest}"/>.
        /// </summary>
        public IRequestHandler<T, T?> ToPutRequestHandler(
            Func<
                IRequestBuilderFactory<T, TArg, TReferences, TArgumentReferences>,
                IRequestBuilder<T, PutItemRequest>
            > requestBuilderSelector
        )
        {
            return new PutRequestHandler<T>(
                new HandlerOptions(),
                requestBuilderSelector(item.ToRequestBuilderFactory()).Build,
                item.Marshaller.Unmarshall
            );
        }

        /// <summary>
        /// Creates a <see cref="PutItemRequest"/> based <see cref="IRequestHandler{T, TArg}"/> from an <see cref="IRequestBuilder{TArg, TRequest}"/>.
        /// </summary>
        public IRequestHandler<T, T?> ToPutRequestHandler(
            Func<
                IRequestBuilderFactory<T, TArg, TReferences, TArgumentReferences>,
                IRequestBuilder<T, PutItemRequest>
            > requestBuilderSelector,
            Action<HandlerOptions> configure
        )
        {
            var options = new HandlerOptions();
            configure(options);
            return new PutRequestHandler<T>(
                options,
                requestBuilderSelector(item.ToRequestBuilderFactory()).Build,
                item.Marshaller.Unmarshall
            );
        }

        /// <summary>
        /// Creates a <see cref="GetItemRequest"/> based <see cref="IRequestHandler{T, TArg}"/> from an <see cref="IRequestBuilder{TArg, TRequest}"/>.
        /// </summary>
        public IRequestHandler<TArg, T?> ToGetRequestHandler(
            Func<
                IRequestBuilderFactory<T, TArg, TReferences, TArgumentReferences>,
                IRequestBuilder<TArg, GetItemRequest>
            > requestBuilderSelector,
            Action<HandlerOptions> configure
        )
        {
            var handlerOptions = new HandlerOptions();
            configure(handlerOptions);
            return new GetRequestHandler<TArg, T>(
                handlerOptions,
                requestBuilderSelector(item.ToRequestBuilderFactory()).Build,
                item.Marshaller.Unmarshall
            );
        }

        /// <summary>
        /// Creates a <see cref="GetItemRequest"/> based <see cref="IRequestHandler{T, TArg}"/> from an <see cref="IRequestBuilder{TArg, TRequest}"/>.
        /// </summary>
        public IRequestHandler<TArg, T?> ToGetRequestHandler(
            Func<
                IRequestBuilderFactory<T, TArg, TReferences, TArgumentReferences>,
                IRequestBuilder<TArg, GetItemRequest>
            > requestBuilderSelector
        )
        {
            return new GetRequestHandler<TArg, T>(
                new HandlerOptions(),
                requestBuilderSelector(item.ToRequestBuilderFactory()).Build,
                item.Marshaller.Unmarshall
            );
        }

        /// <summary>
        /// Creates a <see cref="DeleteItemRequest"/> based <see cref="IRequestHandler{T, TArg}"/> from an <see cref="IRequestBuilder{TArg, TRequest}"/>.
        /// </summary>
        public IRequestHandler<TArg, T?> ToDeleteRequestHandler(
            Func<
                IRequestBuilderFactory<T, TArg, TReferences, TArgumentReferences>,
                IRequestBuilder<TArg, DeleteItemRequest>
            > requestBuilderSelector
        )
        {
            return new DeleteRequestHandler<TArg, T>(
                new HandlerOptions(),
                requestBuilderSelector(item.ToRequestBuilderFactory()).Build,
                item.Marshaller.Unmarshall
            );
        }

        /// <summary>
        /// Creates a <see cref="DeleteItemRequest"/> based <see cref="IRequestHandler{T, TArg}"/> from an <see cref="IRequestBuilder{TArg, TRequest}"/>.
        /// </summary>
        public IRequestHandler<TArg, T?> ToDeleteRequestHandler(
            Func<
                IRequestBuilderFactory<T, TArg, TReferences, TArgumentReferences>,
                IRequestBuilder<TArg, DeleteItemRequest>
            > requestBuilderSelector,
            Action<HandlerOptions> configure
        )
        {
            var options = new HandlerOptions();
            configure(options);
            return new DeleteRequestHandler<TArg, T>(
                options,
                requestBuilderSelector(item.ToRequestBuilderFactory()).Build,
                item.Marshaller.Unmarshall
            );
        }
    }
}
