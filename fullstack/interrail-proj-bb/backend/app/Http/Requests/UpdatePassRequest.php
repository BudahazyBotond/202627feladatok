<?php

namespace App\Http\Requests;

use Illuminate\Contracts\Validation\ValidationRule;
use Illuminate\Foundation\Http\FormRequest;

class UpdatePassRequest extends FormRequest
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
            "scope" => ["required", "string", "in:global,one_country"],
            "country_id" => ["nullable", "integer", "exists:countries,id"],
            "pass_type" => ["required", "string", "in:flexi,continuous"],
            "travel_days" => ["required", "integer", "min:1"],
            "validity_months" => ["nullable", "integer", "min:1"],
            "description" => ["nullable", "string", "max:255"],
            "image" => ["nullable", "string", "max:50"],
        ];
    }
}
