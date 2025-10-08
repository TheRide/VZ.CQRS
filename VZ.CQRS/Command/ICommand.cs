namespace VZ.CQRS.Command;

public interface ICommand<TResponse>;

public interface ICommand : ICommand<int>;