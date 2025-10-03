using System;
using System.Collections.Generic;

namespace Domain.Utils
{
    public class Error : IEquatable<Error>
    {
        public string Message { get; }
        public string Code { get; }

        public IReadOnlyDictionary<string, object>? Metadata { get; }

        public Error(string code, string message, IDictionary<string, object>? metadata = null)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Error code must be provided", nameof(code));
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Error message must be provided", nameof(message));

            Code = code;
            Message = message;
            Metadata = metadata != null
                ? new Dictionary<string, object>(metadata)
                : null;
        }

        public bool Equals(Error? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            if (Code != other.Code) return false;
            if (Message != other.Message) return false;

            if (Metadata == null && other.Metadata == null) return true;
            if (Metadata == null || other.Metadata == null) return false;

            if (Metadata.Count != other.Metadata.Count) return false;
            foreach (var kv in Metadata)
            {
                if (!other.Metadata.TryGetValue(kv.Key, out var otherValue)) return false;
                if (!Equals(kv.Value, otherValue)) return false;
            }

            return true;
        }

        public override bool Equals(object? obj) => Equals(obj as Error);

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(Code);
            hash.Add(Message);
            if (Metadata != null)
            {
                foreach (var kv in Metadata)
                {
                    hash.Add(kv.Key);
                    hash.Add(kv.Value);
                }
            }
            return hash.ToHashCode();
        }

        public override string ToString()
        {
            if (Metadata == null || Metadata.Count == 0)
                return $"{Code}: {Message}";
            else
            {
                var meta = string.Join(", ", Metadata.Select(kv => $"{kv.Key}={kv.Value}"));
                return $"{Code}: {Message} ({meta})";
            }
        }

        public static Error NotFound(string entityName, object key) =>
            new Error("NotFound", $"Entity '{entityName}' with key '{key}' was not found");

        public static Error Validation(string field, string problem) =>
            new Error("Validation", $"Field '{field}': {problem}", new Dictionary<string, object> { { "field", field } });
    }
}
