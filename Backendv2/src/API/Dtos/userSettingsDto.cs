using Backendv2.DB.Data.Models.VTAModels;

namespace Backendv2.src.API.Routes.DTOs.userSettingsDto;

public class UserSettingsDto
{
    public bool Contrast {get; set;}
    public bool LightDarkmode {get; set;}
    public string Language {get; set;} = null!;
    public bool SentenceBar {get; set;}


    public UserSettingsDto() { }
    public UserSettingsDto(UserSetting UserSetting) => 
    (Contrast, LightDarkmode, Language, SentenceBar) = (UserSetting.Contrast, UserSetting.LightDarkmode, UserSetting. Language, UserSetting.SentenceBar);
}