<?php

namespace App\Http\Requests;

use Illuminate\Contracts\Validation\ValidationRule;
use Illuminate\Foundation\Http\FormRequest;

class UpdateClientRequest extends FormRequest
{
    /**
     * Determine if the user is authorized to make this request.
     */
    public function authorize(): bool
    {
        return true;
    }

    /**
     * Get the validation rules that apply to the request.
     *
     * @return array<string, ValidationRule|array<mixed>|string>
     */
    public function rules(): array
    {
        return [
            "name" => ["required","string","max:50"],
            "birth_date" => ["required","date","regex:/[0-9]{4}-[0-9]{2}-[0-9]{2}/"],
            "birth_place" => ["required","max:50","string"],
            "ssn_last_4_digits" => ["required","min:4","max:4", "string"],
        ];
    }
}
