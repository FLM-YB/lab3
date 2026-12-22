#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;

namespace WinFormsApp1
{
    // 1. STRATEGY
    public interface IPaymentStrategy { string ProcessPayment(decimal amount); }
    public class CreditCardPayment : IPaymentStrategy { public string ProcessPayment(decimal amount) => $"💳 Оплачено картой: {amount} руб."; }
    public class PayPalPayment : IPaymentStrategy { public string ProcessPayment(decimal amount) => $"💰 Оплачено через PayPal: {amount} руб."; }
    public class CashPayment : IPaymentStrategy { public string ProcessPayment(decimal amount) => $"💵 Оплата наличными: {amount} руб."; }
    public class SberbankPayment : IPaymentStrategy { public string ProcessPayment(decimal amount) => $"🏦 Sberbank API: Успешно списано {amount} руб."; }
    public class CryptoPayment : IPaymentStrategy { public string ProcessPayment(decimal amount) => $"🪙 Криптовалюта (BTC): Оплачено {amount} руб."; }

    public class OrderStrategy
    {
        private IPaymentStrategy _strategy;
        public void SetPaymentStrategy(IPaymentStrategy strategy) => _strategy = strategy;
        public string ProcessOrder(decimal amount) => _strategy?.ProcessPayment(amount) ?? "Ошибка: Способ оплаты не выбран.";
    }

    // 2. OBSERVER
    public interface IObserver { void Update(string orderStatus, Action<string> logAction); }
    public class ClientNotification : IObserver
    {
        private string _name;
        public ClientNotification(string name) => _name = name;
        public void Update(string status, Action<string> log) => log($"🔔 [Клиент {_name}]: Статус изменен на: {status}");
    }
    public class ManagerNotification : IObserver
    {
        public void Update(string status, Action<string> log) => log($"👔 [Менеджер]: Уведомление: '{status}'");
    }
    public class AnalyticsSystem : IObserver
    {
        public void Update(string status, Action<string> log) => log($"📊 [Аналитика]: Зафиксирован статус: {status}");
    }
    public class OrderObserver
    {
        private List<IObserver> _observers = new List<IObserver>();
        public void AddObserver(IObserver observer) => _observers.Add(observer);
        public void SetStatus(string newStatus, Action<string> logAction)
        {
            foreach (var observer in _observers) observer.Update(newStatus, logAction);
        }
    }

    // 3. COMMAND
    public interface ICommand { void Execute(); void Undo(); string GetName(); }
    public class Lift
    {
        public int CurrentFloor { get; set; } = 1;
        public bool IsDoorOpen { get; set; } = false;
    }
    public class MoveUpCommand : ICommand
    {
        private Lift _lift; public MoveUpCommand(Lift lift) => _lift = lift;
        public void Execute() { if (_lift.CurrentFloor < 5) _lift.CurrentFloor++; }
        public void Undo() { if (_lift.CurrentFloor > 1) _lift.CurrentFloor--; }
        public string GetName() => "Вверх";
    }
    public class MoveDownCommand : ICommand
    {
        private Lift _lift; public MoveDownCommand(Lift lift) => _lift = lift;
        public void Execute() { if (_lift.CurrentFloor > 1) _lift.CurrentFloor--; }
        public void Undo() { if (_lift.CurrentFloor < 5) _lift.CurrentFloor++; }
        public string GetName() => "Вниз";
    }
    public class OpenDoorCommand : ICommand
    {
        private Lift _lift; public OpenDoorCommand(Lift lift) => _lift = lift;
        public void Execute() => _lift.IsDoorOpen = true;
        public void Undo() => _lift.IsDoorOpen = false;
        public string GetName() => "Открыть двери";
    }
    public class CloseDoorCommand : ICommand
    {
        private Lift _lift; public CloseDoorCommand(Lift lift) => _lift = lift;
        public void Execute() => _lift.IsDoorOpen = false;
        public void Undo() => _lift.IsDoorOpen = true;
        public string GetName() => "Закрыть двери";
    }
    public class CommandHistory
    {
        private List<ICommand> _history = new List<ICommand>();
        public void SaveCommand(ICommand command) => _history.Add(command);
        public ICommand UndoLast()
        {
            if (_history.Count == 0) return null;
            var cmd = _history.Last();
            _history.RemoveAt(_history.Count - 1);
            cmd.Undo();
            return cmd;
        }
        public List<string> GetHistoryNames() => _history.Select(c => c.GetName()).Reverse().ToList();
    }
    public class LiftControl
    {
        private CommandHistory _history = new CommandHistory();
        public Lift Lift { get; } = new Lift();
        public void ExecuteCommand(ICommand command) { command.Execute(); _history.SaveCommand(command); }
        public ICommand UndoLastCommand() => _history.UndoLast();
        public List<string> GetHistory() => _history.GetHistoryNames();
    }

    // 4. TEMPLATE METHOD
    public abstract class OrderProcessing
    {
        public void ProcessOrder(Action<string, int> logStep)
        {
            logStep(SelectProduct(), 1);
            logStep(Checkout(), 2);
            logStep(Pay(), 3);
            logStep(Deliver(), 4);
        }
        protected abstract string SelectProduct();
        protected abstract string Checkout();
        protected abstract string Pay();
        protected abstract string Deliver();
    }
    public class StandardOrderProcessing : OrderProcessing
    {
        protected override string SelectProduct() => "📦 [Стандарт] Товар выбран.";
        protected override string Checkout() => "📝 [Стандарт] Заказ оформлен.";
        protected override string Pay() => "💵 [Стандарт] Оплата при получении.";
        protected override string Deliver() => "🚚 [Стандарт] Доставка через 3 дня.";
    }
    public class ExpressOrderProcessing : OrderProcessing
    {
        protected override string SelectProduct() => "📦 [Экспресс] Товар выбран.";
        protected override string Checkout() => "📝 [Экспресс] Срочное оформление.";
        protected override string Pay() => "💳 [Экспресс] Оплата картой онлайн.";
        protected override string Deliver() => "🚁 [Экспресс] Доставка дроном за 2 часа!";
    }

    // 5. ITERATOR
    public class Product
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Popularity { get; set; }
        public Product(string name, string cat, decimal price, int pop) { Name = name; Category = cat; Price = price; Popularity = pop; }
    }
    public interface ICatalogIterator { bool HasNext(); Product Next(); }
    public class CategoryIterator : ICatalogIterator
    {
        private List<Product> _products; private int _pos = 0;
        public CategoryIterator(List<Product> products) => _products = products.OrderBy(p => p.Category).ToList();
        public bool HasNext() => _pos < _products.Count;
        public Product Next() => HasNext() ? _products[_pos++] : null;
    }
    public class PriceIterator : ICatalogIterator
    {
        private List<Product> _products; private int _pos = 0;
        public PriceIterator(List<Product> products) => _products = products.OrderBy(p => p.Price).ToList();
        public bool HasNext() => _pos < _products.Count;
        public Product Next() => HasNext() ? _products[_pos++] : null;
    }
    public class PopularityIterator : ICatalogIterator
    {
        private List<Product> _products; private int _pos = 0;
        public PopularityIterator(List<Product> products) => _products = products.OrderByDescending(p => p.Popularity).ToList();
        public bool HasNext() => _pos < _products.Count;
        public Product Next() => HasNext() ? _products[_pos++] : null;
    }

    // 6. STATE
    public interface IOrderState { void ProcessOrder(OrderStateContext context); string GetStatus(); int GetLevel(); }
    public class NewState : IOrderState
    {
        public void ProcessOrder(OrderStateContext context) => context.SetState(new ProcessingState());
        public string GetStatus() => "🆕 Новый";
        public int GetLevel() => 0;
    }
    public class ProcessingState : IOrderState
    {
        public void ProcessOrder(OrderStateContext context) => context.SetState(new ShippedState());
        public string GetStatus() => "⚙️ В обработке";
        public int GetLevel() => 1;
    }
    public class ShippedState : IOrderState
    {
        public void ProcessOrder(OrderStateContext context) => context.SetState(new DeliveredState());
        public string GetStatus() => "🚚 Отправлен";
        public int GetLevel() => 2;
    }
    public class DeliveredState : IOrderState
    {
        public void ProcessOrder(OrderStateContext context) { }
        public string GetStatus() => "✅ Доставлен";
        public int GetLevel() => 3;
    }
    public class OrderStateContext
    {
        private IOrderState _state;
        public OrderStateContext() => _state = new NewState();
        public void SetState(IOrderState state) => _state = state;
        public void Process() => _state.ProcessOrder(this);
        public string GetCurrentStatus() => _state.GetStatus();
        public int GetCurrentLevel() => _state.GetLevel();
    }

    // 7. MEMENTO
    public class CartMemento
    {
        public List<string> Items { get; private set; }
        public CartMemento(List<string> items) => Items = new List<string>(items);
    }
    public class ShoppingCart
    {
        public List<string> Items { get; private set; } = new List<string>();
        public void AddItem(string item) => Items.Add(item);
        public CartMemento Save() => new CartMemento(Items);
        public void Restore(CartMemento memento) => Items = memento.Items;
    }
    public class Caretaker
    {
        private Stack<CartMemento> _history = new Stack<CartMemento>();
        public void Save(ShoppingCart cart) => _history.Push(cart.Save());
        public bool Undo(ShoppingCart cart)
        {
            if (_history.Count > 0) { cart.Restore(_history.Pop()); return true; }
            return false;
        }
        public int GetSavesCount() => _history.Count;
    }

    // 8. VISITOR
    public interface IVisitor { void VisitProduct(ProductElement product); void VisitBox(BoxElement box); }
    public interface IElement { void Accept(IVisitor visitor); }
    public class ProductElement : IElement
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public ProductElement(string name, decimal price) { Name = name; Price = price; }
        public void Accept(IVisitor visitor) => visitor.VisitProduct(this);
    }
    public class BoxElement : IElement
    {
        public List<IElement> Elements { get; } = new List<IElement>();
        public void Add(IElement element) => Elements.Add(element);
        public void Accept(IVisitor visitor) => visitor.VisitBox(this);
    }
    public class DeliveryCostCalculator : IVisitor
    {
        public decimal TotalCost { get; private set; } = 0;
        public void VisitProduct(ProductElement product) => TotalCost += 150;
        public void VisitBox(BoxElement box) { TotalCost += 100; foreach (var el in box.Elements) el.Accept(this); }
    }
    public class TaxCalculator : IVisitor
    {
        public decimal TotalTax { get; private set; } = 0;
        public void VisitProduct(ProductElement product) => TotalTax += product.Price * 0.2m;
        public void VisitBox(BoxElement box) { foreach (var el in box.Elements) el.Accept(this); }
    }

    // 9. MEDIATOR
    public interface IMediator { void Notify(object sender, string ev, Action<string> log); }
    public class Client
    {
        private IMediator _mediator; public Client(IMediator mediator) => _mediator = mediator;
        public void MakeOrder(Action<string> log) => _mediator.Notify(this, "Клиент сделал заказ", log);
    }
    public class Manager
    {
        private IMediator _mediator; public Manager(IMediator mediator) => _mediator = mediator;
        public void ApproveOrder(Action<string> log) => _mediator.Notify(this, "Менеджер подтвердил заказ", log);
    }
    public class Warehouse
    {
        private IMediator _mediator; public Warehouse(IMediator mediator) => _mediator = mediator;
        public void ShipOrder(Action<string> log) => _mediator.Notify(this, "Склад отгрузил товар", log);
    }
    public class OrderMediator : IMediator
    {
        public Client Client { get; set; }
        public Manager Manager { get; set; }
        public Warehouse Warehouse { get; set; }
        public void Notify(object sender, string ev, Action<string> log)
        {
            log($"📢 {ev}");
            if (sender is Client) Manager.ApproveOrder(log);
            else if (sender is Manager) Warehouse.ShipOrder(log);
            else if (sender is Warehouse) log("✅ Товар доставлен!");
        }
    }

    // 10. CHAIN OF RESPONSIBILITY
    public abstract class Handler
    {
        protected Handler _nextHandler;
        public void SetNext(Handler nextHandler) => _nextHandler = nextHandler;
        public abstract string HandleRequest(decimal amount);
    }
    public class ManagerHandler : Handler
    {
        public override string HandleRequest(decimal amount)
        {
            if (amount <= 1000) return "✅ Менеджер одобрил возврат.";
            return _nextHandler?.HandleRequest(amount) ?? "❌ Отклонено.";
        }
    }
    public class SupervisorHandler : Handler
    {
        public override string HandleRequest(decimal amount)
        {
            if (amount <= 5000) return "✅ Руководитель одобрил возврат.";
            return _nextHandler?.HandleRequest(amount) ?? "❌ Отклонено.";
        }
    }
    public class SupportHandler : Handler
    {
        public override string HandleRequest(decimal amount)
        {
            if (amount <= 10000) return "✅ Служба поддержки одобрила возврат.";
            return _nextHandler?.HandleRequest(amount) ?? "❌ Сумма слишком велика.";
        }
    }
}