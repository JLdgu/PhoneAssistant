using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using PhoneAssistant.Model;
using PhoneAssistant.WPF.Shared;

namespace PhoneAssistant.WPF.Features.Phones;

public partial class EmailViewModel : ObservableObject, IViewModel
{
    private readonly IPhonesRepository _phonesRepository;
    private readonly ILocationsRepository _locationsRepository;
    private readonly IPrintEnvelope _printEnvelope;
    private readonly IPrintDymoLabel _dymoLabel;

    private DeliveryAddressModel? _deliveryAddressModel;

    public EmailViewModel(IPhonesRepository phonesRepository,
                          ILocationsRepository locationsRepository,
                          IPrintEnvelope printEnvelope,
                          IPrintDymoLabel dymoLabel
                          )
    {
        _phonesRepository = phonesRepository ?? throw new ArgumentNullException();
        _locationsRepository = locationsRepository ?? throw new ArgumentNullException();
        _printEnvelope = printEnvelope ?? throw new ArgumentNullException();
        _dymoLabel = dymoLabel ?? throw new ArgumentNullException();

        _deliveryAddressModel = new DeliveryAddressModel(_locationsRepository);
        _deliveryAddressModel.SelectedLocationChanged += DeliveryAddressModel_SelectedLocationChanged;
    }
    private OrderDetails? _orderDetails;
    public OrderDetails OrderDetails
    {
        get => _orderDetails ?? throw new ArgumentNullException();
        set
        {
            _orderDetails = value;
            EnvelopePrinted = false;

            AssetTag = value.Phone.AssetTag ?? string.Empty;
            DeliveryAddress = value.DeliveryAddress;
            Imei = value.Phone.Imei;
            OrderType = value.OrderType;
            PhoneNumber = value.Phone.PhoneNumber ?? string.Empty;
            SelectedLocation = null;
            Ticket = value.Phone.Ticket.ToString() ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(value.Phone.DespatchDetails))
            {
                string[] addressWords = Regex.Split(value.DeliveryAddress, @"[^\p{L}\p{N}]+");
                Location? savedLocation = Locations.FirstOrDefault(location =>
                {
                    string[] locationNameWords = location.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    return locationNameWords.Length == 2 &&
                        locationNameWords.All(word => addressWords.Contains(word, StringComparer.OrdinalIgnoreCase));
                });

                if (savedLocation is not null)
                {
                    SelectedLocation = savedLocation;
                    DeliveryAddress = value.DeliveryAddress;
                }
            }

            GeneratingEmail = true;
            GenerateEmailHtml();
        }
    }

    [ObservableProperty]
    public partial string AssetTag { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool EnvelopePrinted { get; set; } = false;

    [ObservableProperty]
    public partial string Imei { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PrintEnvelopeCommand))]
    public partial OrderType OrderType { get; set; }
    partial void OnOrderTypeChanged(OrderType value)
    {
        OrderDetails.OrderType = OrderType;
        GenerateEmailHtml();
    }

    [ObservableProperty]
    public partial string PhoneNumber { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string? Ticket { get; set; }

    [RelayCommand]
    private async Task CloseAsync()
    {
        await _phonesRepository.UpdateAsync(_orderDetails!.Phone);
        GeneratingEmail = false;
    }

    private bool CanPrintEnvelope() => OrderType != OrderType.None;
    [RelayCommand(CanExecute = nameof(CanPrintEnvelope))]
    private async Task PrintEnvelope()
    {
        if (_orderDetails is null) return;

        await Task.Run(() => _printEnvelope.Execute(_orderDetails.DocumentName, _orderDetails.EnvelopeInsertText));
        EnvelopePrinted = true;
    }

    private bool CanPrintDymoLabel() => SelectedLocation is not null || !string.IsNullOrWhiteSpace(DeliveryAddress);

    [RelayCommand(CanExecute = nameof(CanPrintDymoLabel))]
    private async Task PrintDymoLabel()
    {
        bool includeDate = SelectedLocation is not null && SelectedLocation.Collection;
        await Task.Run(() => _dymoLabel.Execute(DeliveryAddress, includeDate));

        Clipboard.SetText(DeliveryAddress);
    }

    private bool _loaded = false;

    public ObservableCollection<Location> Locations
    {
        get
        {
            return _deliveryAddressModel!.Locations;
        }
    }

    public Location? SelectedLocation
    {
        get
        {
            return _deliveryAddressModel!.SelectedLocation;
        }
        set
        {
            _deliveryAddressModel!.SelectedLocation = value;
            PrintDymoLabelCommand.NotifyCanExecuteChanged();
        }
    }

    private void DeliveryAddressModel_SelectedLocationChanged(object? sender, Location? value)
    {
        OnPropertyChanged(nameof(SelectedLocation));
        if (value is null) return;

        string deliveryAddress = value.Address;
        deliveryAddress = deliveryAddress.Replace("{NewUser}", _orderDetails!.Phone.NewUser);
        deliveryAddress = deliveryAddress.Replace("{SR}", Ticket + " " + _orderDetails.OrderType + " " + _orderDetails.DeviceType);
        deliveryAddress = deliveryAddress.Replace("{PhoneNumber}", PhoneNumber);

        DeliveryAddress = deliveryAddress;
        GenerateEmailHtml();
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PrintDymoLabelCommand))]
    [NotifyPropertyChangedFor(nameof(EmailHtml))]
    public partial string DeliveryAddress { get; set; } = string.Empty;
    partial void OnDeliveryAddressChanged(string value)
    {
        string reformattedAddress = AddressFormatter.ReformatDeliveryAddress(value);
        if (reformattedAddress != value)
        {
            DeliveryAddress = reformattedAddress;
            return;
        }

        if (_orderDetails is null) return;

        _orderDetails.Phone.DespatchDetails = value;

        GenerateEmailHtml();
    }

    [ObservableProperty]
    private bool _generatingEmail;

    [ObservableProperty]
    private string _emailHtml = string.Empty;

    public void GenerateEmailHtml()
    {
        OrderDetails.Execute(SelectedLocation);
        EmailHtml = OrderDetails.EmailText;
    }

    [RelayCommand]
    private void DeliveryAddressTextChanged(TextChangedEventArgs e)
    {
        // Called from the view when the delivery address text changes.
        // Use the existing generation logic to update the email HTML immediately.
        GenerateEmailHtml();
    }

    public async Task LoadAsync()
    {
        if (_loaded) return;

        await _deliveryAddressModel!.LoadAsync();

        _loaded = true;
    }
}