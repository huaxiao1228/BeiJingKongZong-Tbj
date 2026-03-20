//---------------------------------------------------------------------------
//
// Copyright (C) Microsoft Corporation.  All rights reserved.
//
//---------------------------------------------------------------------------

using System;
using System.Globalization;
using System.Resources;

namespace ExtendedGrid.Microsoft.Windows.Controls
{
    /// <summary>
    ///     Retrieves exception strings and other localized strings.
    /// </summary>
    internal static class SR
    {
         internal static string Get(SRID id)
         {
             //return _resourceManager.GetString(id.String);
             return GetString(id.String);
         }

         internal static string Get(SRID id, params object[] args)
         {
             string message = GetString(id.String);
             if (message != null)
             {
                 // Apply arguments to formatted string (if applicable)
                 if (args != null && args.Length > 0)
                 {
                     message = String.Format(CultureInfo.CurrentCulture, message, args);
                 }
             }

             return message;
         }

         private static string GetString(string id)
        {
             switch (id)
             {
                 case "DataGridCellItemAutomationPeer_NameCoreFormat":
                     return "Item: {0}, Column Display Index: {1}";
                 case "CalendarAutomationPeer_CalendarButtonLocalizedControlType":
                     return "Calendar button";
                 case "CalendarAutomationPeer_DayButtonLocalizedControlType":
                     return "Day button";
                 case "CalendarAutomationPeer_BlackoutDayHelpText":
                     return "Blackout Day - {0}";
                 case "Calendar_NextButtonName":
                     return "Next button";
                 case "Calendar_PreviousButtonName":
                     return "Previous button";

                 case "DatePickerAutomationPeer_LocalizedControlType":
                     return "date picker";
                 case "DatePickerTextBox_DefaultWatermarkText":
                     return "<Enter text here>";
                 case "DatePicker_DropDownButtonName":
                     return "Show Calendar";
                 case "DatePicker_WatermarkText":
                     return "Select a date";


                 ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                 //
                 //                          Exception Strings
                 //
                 // The following section is for all strings that will be used by exceptions
                 ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

                 // DataGrid
                 case "DataGrid_ColumnIndexOutOfRange":
                     return "The index for the DataGridColumn with Header '{0}' is out of range. Index must be greater than or equal to 0 and less than Columns.Count.";
                 case "DataGrid_ColumnDisplayIndexOutOfRange":
                     return "The DisplayIndex for the DataGridColumn with Header '{0}' is out of range.  DisplayIndex must be greater than or equal to 0 and less than Columns.Count.";
                 case "DataGrid_DisplayIndexOutOfRange":
                     return "The given DisplayIndex is out of range.  DisplayIndex must be greater than or equal to 0 and less than Columns.Count.";
                 case "DataGrid_InvalidColumnReuse":
                     return "DataGridColumn with Header '{0}' already exists in the Columns collection of a DataGrid. DataGrids cannot share columns and cannot contain duplicate column instances.";
                 case "DataGrid_DuplicateDisplayIndex":
                     return "DisplayIndex is already used for other column.  DisplayIndex should be unique per column.";
                 case "DataGrid_NewColumnInvalidDisplayIndex":
                     return "Cannot add a column with an invalid DisplayIndex to the DataGrid.Columns collection.";
                 case "DataGrid_NullColumn":
                     return "Cannot add a null column to a DataGrid's column collection.";
                 case "DataGrid_ReadonlyCellsItemsSource":
                     return "The ItemsSource for the DataGridCellsPresenter is read-only.";
                 case "DataGrid_InvalidSortDescription":
                     return "The SortDescriptions added are not valid. The probable solutions are to set the CanUserSort on the Column to false, or to use SortMemberPath property on the Column, or to handle the Sorting event on DataGrid.";
                 case "DataGrid_ProbableInvalidSortDescription":
                     return "Items refresh of the DataGrid failed. One of the probable causes is that the SortDescriptions added are not valid, in which case probable solutions are to set the CanUserSort on the Column to false, or to use SortMemberPath property on the Column, or to handle the Sorting event on DataGrid.";
                 case "DataGrid_AutomationInvokeFailed":
                     return "Invoke operation failed. Cannot edit another cell or row while the current one has validation errors.";

                 // DataGrid Length
                 case "DataGridLength_InvalidType":
                     return "Invalid type.";
                 case "DataGridLength_Infinity":
                     return "Value should not be infinity.";

                 // DataGrid Selection
                 case "DataGrid_CannotSelectCell":
                     return "Cannot change cell selection when the SelectionUnit is FullRow.";
                 case "DataGridRow_CannotSelectRowWhenCells":
                     return "The current value of the SelectionUnit property on the parent DataGrid prevents rows from being selected.";

                 // SelectedCellsCollection
                 case "SelectedCellsCollection_InvalidItem":
                     return "The DataGridItem is invalid.";
                 case "SelectedCellsCollection_DuplicateItem":
                     return "The collection already contains the item.";

                 // VirtualizedCellInfoCollection
                 case "VirtualizedCellInfoCollection_IsReadOnly":
                     return "The collection cannot be modified.";
                 case "VirtualizedCellInfoCollection_DoesNotSupportIndexChanges":
                     return "This collection does not support changing values with specific indexes.";

                 // Copy
                 case "ClipboardCopyMode_Disabled":
                     return "Cannot perform copy if ClipboardCopyMode is None.";

                 //Calendar
                 case "Calendar_OnDisplayModePropertyChanged_InvalidValue":
                     return "DisplayMode value is not valid.";
                 case "Calendar_OnFirstDayOfWeekChanged_InvalidValue":
                     return "FirstDayOfWeek value is not valid.";
                 case "Calendar_OnSelectedDateChanged_InvalidValue":
                     return "SelectedDate value is not valid.";
                 case "Calendar_OnSelectedDateChanged_InvalidOperation":
                     return "The SelectedDate property cannot be set when the selection mode is None.";
                 case "CalendarCollection_MultiThreadedCollectionChangeNotSupported":
                     return "This type of Collection does not support changes to its SourceCollection from a thread different from the Dispatcher thread.";
                 case "Calendar_CheckSelectionMode_InvalidOperation":
                     return "The SelectedDates collection can be changed only in a multiple selection mode. Use the SelectedDate in a single selection mode.";
                 case "Calendar_OnSelectionModeChanged_InvalidValue":
                     return "SelectionMode value is not valid.";
                 case "Calendar_UnSelectableDates":
                     return "Value is not valid.";

                 //DatePicker
                 case "DatePickerTextBox_TemplatePartIsOfIncorrectType":
                     return "The template part {0} is not an instance of {1}.";
                 case "DatePicker_OnSelectedDateFormatChanged_InvalidValue":
                     return "DatePickerFormat value is not valid.";


                 ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                 //
                 //                         UIAutomation strings
                 //
                 ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

                 case "CalendarAutomationPeer_MonthMode":
                     return "Month";
                 case "CalendarAutomationPeer_YearMode":
                     return "Year";
                 case "CalendarAutomationPeer_DecadeMode":
                     return "Decade";
             }
             return "";
        }

         // Get exception string resources for current locale
         private static ResourceManager _resourceManager = new ResourceManager("ExceptionStringTable", typeof(SR).Assembly);
    }
}
