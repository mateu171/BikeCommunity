import type { InputHTMLAttributes, ReactNode } from 'react'

interface FormInputProps extends InputHTMLAttributes<HTMLInputElement> {
  label?: string
  error?: string
  icon?: ReactNode
  rightElement?: ReactNode
}

function FormInput({
  label,
  error,
  icon,
  rightElement,
  id,
  className = '',
  ...props
}: FormInputProps) {
  const inputId = id ?? props.name

  return (
    <div className="space-y-2">
      {label && (
        <label htmlFor={inputId} className="block text-sm font-medium text-gray-700">
          {label}
        </label>
      )}

      <div className="relative">
        {icon && (
          <div className="pointer-events-none absolute inset-y-0 left-0 flex items-center pl-3 text-gray-400">
            {icon}
          </div>
        )}

        <input
          id={inputId}
          {...props}
          className={`w-full rounded-xl border bg-white px-4 py-3 text-sm text-gray-900 transition outline-none placeholder:text-gray-400 focus:ring-2 ${
            icon ? 'pl-10' : ''
          } ${rightElement ? 'pr-11' : ''} ${
            error
              ? 'border-red-400 focus:border-red-400 focus:ring-red-100'
              : 'border-gray-200 focus:border-green-600 focus:ring-green-100'
          } ${className}`}
        />

        {rightElement && (
          <div className="absolute inset-y-0 right-0 flex items-center pr-3">{rightElement}</div>
        )}
      </div>

      {error && <p className="text-sm text-red-600">{error}</p>}
    </div>
  )
}

export default FormInput
