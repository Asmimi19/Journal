using Microsoft.Maui.Storage;
using System.Security.Cryptography;
using System.Text;

namespace Journal;

public static class PinService
{
    private const string PinKey = "USER_PIN_HASH";

    // =========================
    // CHECK IF PIN EXISTS
    // =========================
    public static async Task<bool> HasPinAsync()
    {
        var pin = await SecureStorage.GetAsync(PinKey);
        return !string.IsNullOrEmpty(pin);
    }

    // =========================
    // SAVE PIN
    // =========================
    public static async Task SavePinAsync(string pin)
    {
        var hash = HashPin(pin);
        await SecureStorage.SetAsync(PinKey, hash);
    }

    // =========================
    // VERIFY PIN
    // =========================
    public static async Task<bool> VerifyPinAsync(string pin)
    {
        var storedHash = await SecureStorage.GetAsync(PinKey);
        if (storedHash == null) return false;

        return storedHash == HashPin(pin);
    }

    // =========================
    // CHANGE PIN
    // =========================
    public static async Task ChangePinAsync(string newPin)
    {
        await SavePinAsync(newPin);
    }

    // =========================
    // CLEAR PIN (RESET)
    // =========================
    public static void ClearPin()
    {
        SecureStorage.Remove(PinKey);
    }

    // =========================
    // HASHING
    // =========================
    private static string HashPin(string pin)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(pin));
        return Convert.ToBase64String(bytes);
    }


    public static async Task ClearPinAsync()
    {
        await SecureStorage.SetAsync("USER_PIN_HASH", string.Empty);
    }
}
