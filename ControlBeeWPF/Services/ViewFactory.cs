using System;
using ControlBee.Constants;
using ControlBee.Interfaces;
using ControlBeeWPF.Interfaces;
using ControlBeeWPF.ViewModels;
using ControlBeeWPF.Views;
using Microsoft.Extensions.DependencyInjection;
using Dict = System.Collections.Generic.Dictionary<string, object?>;
using UserControl = System.Windows.Controls.UserControl;

namespace ControlBeeWPF.Services;

public class ViewFactory(IServiceProvider serviceProvider) : IViewFactory
{
    [Obsolete]
    public virtual UserControl? Create(Type viewType, params object?[]? args) // TODO: Migrate to Create<T>().
    {
        if (viewType == typeof(JogView))
        {
            var actorName = (string)args![0]!;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewModel = new JogViewModel(actorName, actorRegistry);
            var view = new JogView(viewModel);
            return view;
        }

        if (viewType == typeof(DigitalInputStatusBarView))
        {
            var actorName = (string)args![0]!;
            var itemPath = (string)args![1]!;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewModel = new DigitalInputViewModel(actorRegistry, actorName, itemPath);
            var view = new DigitalInputStatusBarView(viewModel);
            return view;
        }

        if (viewType == typeof(DigitalOutputStatusBarView))
        {
            var actorName = (string)args![0]!;
            var itemPath = (string)args![1]!;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewModel = new DigitalOutputViewModel(actorRegistry, actorName, itemPath);
            var view = new DigitalOutputStatusBarView(viewModel);
            return view;
        }

        if (viewType == typeof(AnalogInputStatusBarView))
        {
            var actorName = (string)args![0]!;
            var itemPath = (string)args![1]!;
            var properties = args.Length > 2 ? (Dict?)args[2] : null;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewModel = new AnalogInputViewModel(actorRegistry, actorName, itemPath);
            var view = new AnalogInputStatusBarView(viewModel);
            foreach (var (propertyName, value) in properties ?? [])
            {
                var property = view.GetType().GetProperty(propertyName);
                property?.SetValue(view, value);
            }

            return view;
        }

        if (viewType == typeof(AnalogOutputStatusBarView))
        {
            var actorName = (string)args![0]!;
            var itemPath = (string)args![1]!;
            var properties = args.Length > 2 ? (Dict?)args[2] : null;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewModel = new AnalogOutputViewModel(actorRegistry, actorName, itemPath);
            var view = new AnalogOutputStatusBarView(viewModel, this);
            foreach (var (propertyName, value) in properties ?? [])
            {
                var property = view.GetType().GetProperty(propertyName);
                property?.SetValue(view, value);
            }

            return view;
        }

        if (viewType == typeof(CounterStatusBarView))
        {
            var actorName = (string)args![0]!;
            var itemPath = (string)args![1]!;
            var properties = args.Length > 2 ? (Dict?)args[2] : null;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewModel = new CounterViewModel(actorRegistry, actorName, itemPath);
            var view = new CounterStatusBarView(viewModel, this);
            foreach (var (propertyName, value) in properties ?? [])
            {
                var property = view.GetType().GetProperty(propertyName);
                property?.SetValue(view, value);
            }

            return view;
        }

        if (viewType == typeof(VariableStatusBarView))
        {
            var actorName = (string)args![0]!;
            var itemPath = (string)args![1]!;
            var subItemPath = args.Length > 2 ? (object[]?)args[2] : null;
            var properties = args.Length > 3 ? (Dict?)args[3] : null;
            var viewFactory = serviceProvider.GetRequiredService<IViewFactory>();
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewModel = new VariableViewModel(actorRegistry, actorName, itemPath, subItemPath);
            var view = new VariableStatusBarView(viewFactory, viewModel);
            foreach (var (propertyName, value) in properties ?? [])
            {
                var property = view.GetType().GetProperty(propertyName);
                property?.SetValue(view, value);
            }

            return view;
        }

        if (viewType == typeof(AxisStatusView))
        {
            var actorName = (string)args![0]!;
            var itemPath = (string)args![1]!;
            var index = (int)args![2]!;
            var shortMode = args.Length > 3 && (bool)args[3]!;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewModel = new AxisStatusViewModel(actorRegistry, actorName, itemPath);
            var view = new AxisStatusView(viewModel, shortMode, index);
            return view;
        }

        if (viewType == typeof(TeachingAxisStatusView))
        {
            var actorName = (string)args![0]!;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var view = new TeachingAxisStatusView(actorName, actorRegistry, this);
            return view;
        }

        if (viewType == typeof(TeachingJogView))
        {
            var actorName = (string)args![0]!;
            var positionItemPath = (string)args[1]!;
            var location = (object[])args[2]!;
            var jogView = args.Length > 3 ? (UserControl)args[3]! : null;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var dialogService = serviceProvider.GetRequiredService<IDialogService>();
            var viewModel = new TeachingJogViewModel(
                actorName,
                positionItemPath,
                location,
                actorRegistry,
                dialogService
            );
            if (jogView == null)
            {
                var jogViewModel = new JogViewModel(actorName, actorRegistry);
                jogView = new JogView(jogViewModel);
            }

            var view = new TeachingJogView(viewModel, jogView);
            return view;
        }

        if (viewType == typeof(InspectionContainerView))
        {
            var visionDeviceName = (string)args![0]!;
            var options = (Dict)args[1]!;
            var deviceManager = serviceProvider.GetRequiredService<IDeviceManager>();
            var systemConfigurations = serviceProvider.GetRequiredService<ISystemConfigurations>();
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewModel = new VisionStatusViewModel(visionDeviceName, deviceManager);
            var view = new InspectionContainerView(
                viewModel,
                systemConfigurations,
                actorRegistry,
                options
            );
            return view;
        }

        if (viewType == typeof(EventView))
        {
            var severities = (DialogSeverity[])args![0]!;
            var eventManager = serviceProvider.GetRequiredService<IEventManager>();
            var viewModel = new EventViewModel(eventManager, severities);
            var view = new EventView(viewModel);
            return view;
        }

        if (viewType == typeof(EditableFrameView))
        {
            var content = (UserControl)args![0]!;
            var systemConfigurations = serviceProvider.GetRequiredService<ISystemConfigurations>();
            var variableManager = serviceProvider.GetRequiredService<IVariableManager>();
            var viewModel = new EditableFrameViewModel(variableManager);
            var view = new EditableFrameView(systemConfigurations, viewModel, content);
            return view;
        }

        if (viewType == typeof(DigitalInputVariableBoolRectView))
        {
            var actorName = (string)args![0]!;
            var digitalInputItemPath = (string)args![1]!;
            var variableItemPath = (string)args![2]!;
            var variableSubItem = args.Length > 3 ? (object[]?)args[3] : null;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var digitalInputViewModel = new DigitalInputViewModel(
                actorRegistry,
                actorName,
                digitalInputItemPath
            );
            var variableViewModel = new VariableViewModel(
                actorRegistry,
                actorName,
                variableItemPath,
                variableSubItem
            );
            var view = new DigitalInputVariableBoolRectView(
                digitalInputViewModel,
                variableViewModel
            );
            return view;
        }

        if (viewType == typeof(InitializationView))
        {
            var excludedActors = args!.Length > 0 ? (List<string>)args[0]! : null;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewModel = new InitializationViewModel(actorRegistry, excludedActors);
            var view = new InitializationView(actorRegistry, viewModel);
            return view;
        }

        return null;
    }

    public virtual T? Create<T>(params object?[]? args)
        where T : class
    {
        if (typeof(T) == typeof(NumpadView))
        {
            var initialValue = (string)args![0]!;
            var allowDecimal = args![1] is true;
            var minValue = args.Length > 2 ? (string?)args[2] : null;
            var maxValue = args.Length > 3 ? (string?)args[3] : null;
            var isPasswordMode = args.Length > 4 && args[4] is true;
            var viewModel = new NumpadViewModel(
                initialValue,
                allowDecimal,
                minValue!,
                maxValue!,
                isPasswordMode
            );
            var view = new NumpadView(viewModel);
            return (view as T)!;
        }

        if (typeof(T) == typeof(LoginView))
        {
            var userManager = serviceProvider.GetRequiredService<IUserManager>();
            var viewModel = new LoginViewModel(userManager);
            var view = new LoginView(viewModel);
            return (view as T)!;
        }

        if (typeof(T) == typeof(UserManagementView))
        {
            var userManager = serviceProvider.GetRequiredService<IUserManager>();
            var authorityLevels = serviceProvider.GetRequiredService<IAuthorityLevels>();
            var viewModel = new UserManagementViewModel(userManager, authorityLevels);
            var view = new UserManagementView(viewModel);
            return (view as T)!;
        }

        if (typeof(T) == typeof(IoView))
        {
            var actorName = (string)args![0]!;
            var columns = (int)args![1]!;
            var pageSize = (int?)args.ElementAtOrDefault(2);
            var maxVisiblePages = (int?)args.ElementAtOrDefault(3);
            var filterByItemPath = (string[]?)args.ElementAtOrDefault(4);
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var view = new IoView(
                actorName,
                columns,
                actorRegistry,
                this,
                pageSize,
                maxVisiblePages,
                filterByItemPath
            );
            return (view as T)!;
        }

        if (typeof(T) == typeof(VariableItemView))
        {
            var variableViewModel = (VariableViewModel)args![0]!;
            var viewFactory = serviceProvider.GetRequiredService<IViewFactory>();
            var view = new VariableItemView(viewFactory, variableViewModel);
            return (view as T)!;
        }

        if (typeof(T) == typeof(VariableGridView))
        {
            var rowCount = (int)args![0]!;
            var colCount = (int)args![1]!;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewFactory = serviceProvider.GetRequiredService<IViewFactory>();
            var variableGridViewModel = new VariableGridViewModel(actorRegistry);
            var view = new VariableGridView(viewFactory, variableGridViewModel, rowCount, colCount);
            return (view as T)!;
        }

        if (typeof(T) == typeof(PositionVariableListView))
        {
            var axisLabels = (string[])args!.ElementAtOrDefault(0)!;
            var tolerance = (double?)args!.ElementAtOrDefault(1);
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewFactory = serviceProvider.GetRequiredService<IViewFactory>();
            var positionVariableListViewModel = new PositionVariableListViewModel(actorRegistry);
            var view = new PositionVariableListView(
                viewFactory,
                positionVariableListViewModel,
                axisLabels,
                tolerance
            );
            return (view as T)!;
        }

        if (typeof(T) == typeof(InPositionIndicatorView))
        {
            var axisStatusViewModels = (IEnumerable<AxisStatusViewModel>)args![0]!;
            var variableViewModels = (IEnumerable<VariableViewModel>)args![1]!;
            var tolerance = (double)args![2]!;
            var viewModel = new InPositionIndicatorViewModel(
                axisStatusViewModels.ToArray(),
                variableViewModels.ToArray(),
                tolerance
            );
            var view = new InPositionIndicatorView(viewModel);
            return (view as T)!;
        }

        if (typeof(T) == typeof(DigitalOutputGridView))
        {
            var rowCount = (int)args![0]!;
            var colCount = (int)args![1]!;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewModel = new DigitalOutputGridViewModel(actorRegistry);
            var view = new DigitalOutputGridView(viewModel, rowCount, colCount);
            return (view as T)!;
        }

        if (typeof(T) == typeof(DigitalInputGridView))
        {
            var rowCount = (int)args![0]!;
            var colCount = (int)args![1]!;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewModel = new DigitalInputGridViewModel(actorRegistry);
            var view = new DigitalInputGridView(viewModel, rowCount, colCount);
            return (view as T)!;
        }

        if (typeof(T) == typeof(OperationBlockOverlayView))
        {
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewFactory = serviceProvider.GetRequiredService<IViewFactory>();
            var view = new OperationBlockOverlayView(actorRegistry, viewFactory, (Dict)args![0]!);
            return (view as T)!;
        }

        if (typeof(T) == typeof(IoMonitorView))
        {
            var columns = (int?)args!.ElementAtOrDefault(0);
            var initialActor = (string?)args!.ElementAtOrDefault(1);
            var buttonRenames = (Dictionary<string, string>?)args!.ElementAtOrDefault(2);
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewFactory = serviceProvider.GetRequiredService<IViewFactory>();
            var view = new IoMonitorView(
                viewFactory,
                actorRegistry,
                columns,
                initialActor,
                buttonRenames
            );
            return (view as T)!;
        }

        if (typeof(T) == typeof(DigitalInputStatusBarViewV2))
        {
            var actorName = (string)args![0]!;
            var itemPath = (string)args![1]!;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewModel = new DigitalInputViewModel(actorRegistry, actorName, itemPath);
            var view = new DigitalInputStatusBarViewV2(viewModel);
            return (view as T)!;
        }

        if (typeof(T) == typeof(DigitalOutputStatusBarViewV2))
        {
            var actorName = (string)args![0]!;
            var itemPath = (string)args![1]!;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewModel = new DigitalOutputViewModel(actorRegistry, actorName, itemPath);
            var view = new DigitalOutputStatusBarViewV2(viewModel);
            return (view as T)!;
        }

        if (typeof(T) == typeof(LotoPasswordInputView))
        {
            const int defaultMinimumPasswordLength = 4;
            var minimumPasswordLength =
                args?.Length > 0 ? (int)args[0]! : defaultMinimumPasswordLength;
            var view = new LotoPasswordInputView(this, minimumPasswordLength);
            return (view as T)!;
        }

        if (typeof(T) == typeof(AxisControlView))
        {
            var positionUnit = (string)args![0]!;
            var velocityUnit = (string)args![1]!;
            var accelDecelUnit = (string)args![2]!;
            var jerkUnit = (string?)args.ElementAtOrDefault(3);
            var useJerkRatio = (bool)args.ElementAtOrDefault(4)!;
            var actorRegistry = serviceProvider.GetRequiredService<IActorRegistry>();
            var viewModel = new AxisControlViewModel();
            var view = new AxisControlView(
                actorRegistry,
                this,
                viewModel,
                positionUnit,
                velocityUnit,
                accelDecelUnit,
                jerkUnit,
                useJerkRatio
            );
            return (view as T)!;
        }

        return null;
    }
}
