using System.Runtime.InteropServices;

namespace NuttX.Lvgl.Interop;

internal static unsafe partial class LvNative
{
    // Port & Event Loop
    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_port_init")]
    internal static partial int PortInit(byte* displayPath, byte* inputPath);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_port_deinit")]
    internal static partial void PortDeinit();

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_port_timer_handler")]
    internal static partial uint PortTimerHandler();

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_port_tick_inc")]
    internal static partial void PortTickInc(uint ms);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_screen_active")]
    internal static partial nint ScreenActive();

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_screen_load")]
    internal static partial void ScreenLoad(nint scr);

    // Styles
    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_style_create")]
    internal static partial nint StyleCreate();

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_style_delete")]
    internal static partial void StyleDelete(nint style);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_style_set_bg_color_hex")]
    internal static partial void StyleSetBgColorHex(nint style, uint hex);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_style_set_text_color_hex")]
    internal static partial void StyleSetTextColorHex(nint style, uint hex);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_style_set_border_color_hex")]
    internal static partial void StyleSetBorderColorHex(nint style, uint hex);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_style_set_bg_opa")]
    internal static partial void StyleSetBgOpa(nint style, byte opa);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_style_set_radius")]
    internal static partial void StyleSetRadius(nint style, int radius);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_style_set_border_width")]
    internal static partial void StyleSetBorderWidth(nint style, int width);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_style_set_pad_all")]
    internal static partial void StyleSetPadAll(nint style, int pad);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_style_set_pad_row")]
    internal static partial void StyleSetPadRow(nint style, int pad);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_style_set_pad_column")]
    internal static partial void StyleSetPadColumn(nint style, int pad);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_add_style")]
    internal static partial void ObjAddStyle(nint obj, nint style, uint selector);

    // Object Inline Style Shortcuts
    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_style_bg_color_hex")]
    internal static partial void ObjSetStyleBgColorHex(nint obj, uint hex, uint selector);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_style_text_color_hex")]
    internal static partial void ObjSetStyleTextColorHex(nint obj, uint hex, uint selector);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_style_bg_opa")]
    internal static partial void ObjSetStyleBgOpa(nint obj, byte opa, uint selector);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_style_radius")]
    internal static partial void ObjSetStyleRadius(nint obj, int radius, uint selector);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_style_pad_all")]
    internal static partial void ObjSetStylePadAll(nint obj, int pad, uint selector);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_style_pad_row")]
    internal static partial void ObjSetStylePadRow(nint obj, int pad, uint selector);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_style_pad_column")]
    internal static partial void ObjSetStylePadColumn(nint obj, int pad, uint selector);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_style_border_width")]
    internal static partial void ObjSetStyleBorderWidth(nint obj, int width, uint selector);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_style_border_color_hex")]
    internal static partial void ObjSetStyleBorderColorHex(nint obj, uint hex, uint selector);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_style_text_font_size")]
    internal static partial void ObjSetStyleTextFontSize(nint obj, uint fontSize, uint selector);

    // Base Object Operations
    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_create")]
    internal static partial nint ObjCreate(nint parent);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_delete")]
    internal static partial void ObjDelete(nint obj);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_clean")]
    internal static partial void ObjClean(nint obj);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_pos")]
    internal static partial void ObjSetPos(nint obj, int x, int y);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_x")]
    internal static partial void ObjSetX(nint obj, int x);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_y")]
    internal static partial void ObjSetY(nint obj, int y);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_size")]
    internal static partial void ObjSetSize(nint obj, int w, int h);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_width")]
    internal static partial void ObjSetWidth(nint obj, int w);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_height")]
    internal static partial void ObjSetHeight(nint obj, int h);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_align")]
    internal static partial void ObjAlign(nint obj, uint align, int xOfs, int yOfs);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_center")]
    internal static partial void ObjCenter(nint obj);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_add_flag")]
    internal static partial void ObjAddFlag(nint obj, uint flag);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_remove_flag")]
    internal static partial void ObjRemoveFlag(nint obj, uint flag);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_has_flag")]
    [return: MarshalAs(UnmanagedType.I1)]
    internal static partial bool ObjHasFlag(nint obj, uint flag);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_add_state")]
    internal static partial void ObjAddState(nint obj, uint state);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_remove_state")]
    internal static partial void ObjRemoveState(nint obj, uint state);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_has_state")]
    [return: MarshalAs(UnmanagedType.I1)]
    internal static partial bool ObjHasState(nint obj, uint state);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_flex_flow")]
    internal static partial void ObjSetFlexFlow(nint obj, uint flow);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_flex_align")]
    internal static partial void ObjSetFlexAlign(nint obj, uint mainPlace, uint crossPlace, uint trackCrossPlace);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_set_flex_grow")]
    internal static partial void ObjSetFlexGrow(nint obj, byte grow);

    // Label
    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_label_create")]
    internal static partial nint LabelCreate(nint parent);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_label_set_text")]
    internal static partial void LabelSetText(nint obj, byte* text);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_label_get_text")]
    internal static partial nint LabelGetText(nint obj);

    // Button
    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_button_create")]
    internal static partial nint ButtonCreate(nint parent);

    // Slider
    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_slider_create")]
    internal static partial nint SliderCreate(nint parent);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_slider_set_value")]
    internal static partial void SliderSetValue(nint obj, int value, [MarshalAs(UnmanagedType.I1)] bool anim);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_slider_get_value")]
    internal static partial int SliderGetValue(nint obj);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_slider_set_range")]
    internal static partial void SliderSetRange(nint obj, int min, int max);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_slider_set_min_value")]
    internal static partial void SliderSetMinValue(nint obj, int min);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_slider_set_max_value")]
    internal static partial void SliderSetMaxValue(nint obj, int max);

    // Bar
    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_bar_create")]
    internal static partial nint BarCreate(nint parent);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_bar_set_value")]
    internal static partial void BarSetValue(nint obj, int value, [MarshalAs(UnmanagedType.I1)] bool anim);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_bar_get_value")]
    internal static partial int BarGetValue(nint obj);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_bar_set_range")]
    internal static partial void BarSetRange(nint obj, int min, int max);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_bar_set_min_value")]
    internal static partial void BarSetMinValue(nint obj, int min);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_bar_set_max_value")]
    internal static partial void BarSetMaxValue(nint obj, int max);

    // Switch
    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_switch_create")]
    internal static partial nint SwitchCreate(nint parent);

    // Checkbox
    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_checkbox_create")]
    internal static partial nint CheckboxCreate(nint parent);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_checkbox_set_text")]
    internal static partial void CheckboxSetText(nint obj, byte* text);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_checkbox_get_text")]
    internal static partial nint CheckboxGetText(nint obj);

    // Arc
    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_arc_create")]
    internal static partial nint ArcCreate(nint parent);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_arc_set_value")]
    internal static partial void ArcSetValue(nint obj, int value);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_arc_get_value")]
    internal static partial int ArcGetValue(nint obj);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_arc_set_range")]
    internal static partial void ArcSetRange(nint obj, int min, int max);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_arc_set_min_value")]
    internal static partial void ArcSetMinValue(nint obj, int min);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_arc_set_max_value")]
    internal static partial void ArcSetMaxValue(nint obj, int max);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_arc_set_bg_angles")]
    internal static partial void ArcSetBgAngles(nint obj, int start, int end);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_arc_set_rotation")]
    internal static partial void ArcSetRotation(nint obj, int rotation);

    // Textarea
    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_textarea_create")]
    internal static partial nint TextareaCreate(nint parent);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_textarea_set_text")]
    internal static partial void TextareaSetText(nint obj, byte* text);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_textarea_get_text")]
    internal static partial nint TextareaGetText(nint obj);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_textarea_set_placeholder_text")]
    internal static partial void TextareaSetPlaceholderText(nint obj, byte* text);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_textarea_set_one_line")]
    internal static partial void TextareaSetOneLine(nint obj, [MarshalAs(UnmanagedType.I1)] bool en);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_textarea_set_password_mode")]
    internal static partial void TextareaSetPasswordMode(nint obj, [MarshalAs(UnmanagedType.I1)] bool en);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_textarea_set_max_length")]
    internal static partial void TextareaSetMaxLength(nint obj, uint maxLen);

    // Dropdown
    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_dropdown_create")]
    internal static partial nint DropdownCreate(nint parent);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_dropdown_set_options")]
    internal static partial void DropdownSetOptions(nint obj, byte* options);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_dropdown_set_selected")]
    internal static partial void DropdownSetSelected(nint obj, uint index);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_dropdown_get_selected")]
    internal static partial uint DropdownGetSelected(nint obj);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_dropdown_get_option_count")]
    internal static partial uint DropdownGetOptionCount(nint obj);

    // Roller
    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_roller_create")]
    internal static partial nint RollerCreate(nint parent);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_roller_set_options")]
    internal static partial void RollerSetOptions(nint obj, byte* options, uint mode);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_roller_set_selected")]
    internal static partial void RollerSetSelected(nint obj, uint index, [MarshalAs(UnmanagedType.I1)] bool anim);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_roller_get_selected")]
    internal static partial uint RollerGetSelected(nint obj);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_roller_set_visible_row_count")]
    internal static partial void RollerSetVisibleRowCount(nint obj, uint count);

    // Spinner
    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_spinner_create")]
    internal static partial nint SpinnerCreate(nint parent);

    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_spinner_set_anim_params")]
    internal static partial void SpinnerSetAnimParams(nint obj, uint durationMs, uint arcAngle);

    // Event Bridge
    [LibraryImport(NativeLib.Name, EntryPoint = "lv_cs_obj_add_event_cb")]
    internal static partial nint ObjAddEventCb(
        nint obj,
        delegate* unmanaged[Cdecl]<nint, uint, nint, nint, void> cb,
        uint filterCode,
        nint userId);
}
